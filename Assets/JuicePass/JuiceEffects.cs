using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class JuiceEffects : MonoBehaviour
{
    public static JuiceEffects Instance {get;private set;}
    public static bool Active=>Instance!=null && Instance.enabled && Instance.EffectsEnabled;
    public static bool IsPaused=>Instance!=null && (Instance.paused || Instance.appPaused);
    public static bool IsTransientFreeze=>Instance!=null && Instance.ownsStop;
    public JuiceSettings Config {get;private set;}
    public bool EffectsEnabled {get;private set;}=true;
    public int EmittedBursts {get;private set;}
    public JuiceEvent LastEvent {get;private set;}
    public float MeasuredFPS {get;private set;}
    public Volume SceneVolume {get;private set;}
    ParticleSystem[] pool;
    int next,frames;
    float sampleTime;
    bool paused,appPaused,ownsStop,originalPost;
    readonly int[] counts=new int[7];
    public int Count(JuiceEvent effect)=>counts[(int)effect];
    public bool TransitionPending=>transition!=null;
    double stopUntil,transitionAt;
    Action transition;
    JuiceFlash[] flashes=Array.Empty<JuiceFlash>();
    JuiceCameraShake shake;
    UniversalAdditionalCameraData cameraData;
    JuiceWinParticles winOverlay;

    public static void Ensure(){if(Instance==null)new GameObject("Mountain Adventure Juice").AddComponent<JuiceEffects>();}
    void Awake()
    {
        if(Instance!=null){Destroy(gameObject);return;}
        Instance=this;DontDestroyOnLoad(gameObject);
        Config=Resources.Load<JuiceSettings>("JuicePass/JuiceSettings");
        if(Config==null){Debug.LogError("JuiceSettings missing. Run Assignment 13 Prepare.");enabled=false;return;}
        #if UNITY_EDITOR
        EffectsEnabled=!UnityEditor.SessionState.GetBool("MountainAdventure.A13.RegressionFXOff",false);
        #endif
        Application.targetFrameRate=60;
        pool=new ParticleSystem[Config.poolSize];
        for(int i=0;i<pool.Length;i++)pool[i]=CreateBurst(i);
        var overlay=new GameObject("Victory particle overlay",typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler));overlay.transform.SetParent(transform);
        var canvas=overlay.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=50;
        var scaler=overlay.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);
        var graphic=new GameObject("Victory particles",typeof(RectTransform),typeof(CanvasRenderer),typeof(JuiceWinParticles));graphic.transform.SetParent(overlay.transform,false);
        winOverlay=graphic.GetComponent<JuiceWinParticles>();var rect=graphic.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;winOverlay.raycastTarget=false;
        SceneManager.sceneLoaded+=Loaded;
    }
    ParticleSystem CreateBurst(int index)
    {
        var go=new GameObject("Burst pool "+index);go.transform.SetParent(transform);
        var p=go.AddComponent<ParticleSystem>();p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=p.main;main.loop=false;main.playOnAwake=false;main.duration=0.6f;
        main.startLifetime=new ParticleSystem.MinMaxCurve(.22f,.5f);main.startSpeed=new ParticleSystem.MinMaxCurve(1.1f,3.2f);
        main.startSize=new ParticleSystem.MinMaxCurve(.045f,.11f);main.maxParticles=Config.maxParticlesPerBurst;
        main.simulationSpace=ParticleSystemSimulationSpace.World;main.useUnscaledTime=true;
        var emission=p.emission;emission.enabled=false;
        var shape=p.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Circle;shape.radius=.12f;
        var color=p.colorOverLifetime;color.enabled=true;var gradient=new Gradient();
        gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});color.color=gradient;
        var size=p.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
        var renderer=go.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=Config.particleMaterial;renderer.sortingOrder=18;
        renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.maxParticleSize=.025f;
        return p;
    }
    void Loaded(Scene scene,LoadSceneMode mode)
    {
        CancelStop();transition=null;paused=false;appPaused=false;
        winOverlay.Bind(null,null);
        foreach(var p in pool)p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var all=new System.Collections.Generic.List<JuiceFlash>();
        var actors=new System.Collections.Generic.HashSet<GameObject>();
        foreach(var root in scene.GetRootGameObjects())foreach(var sprite in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            Component owner=sprite.GetComponentInParent<PlayerController>();
            if(owner==null)owner=sprite.GetComponentInParent<EnemyAgent2D>();
            if(owner==null)owner=sprite.GetComponentInParent<BossHealth>();
            if(owner==null)continue;
            actors.Add(owner.gameObject);
            var flash=sprite.GetComponent<JuiceFlash>();if(flash==null)flash=sprite.gameObject.AddComponent<JuiceFlash>();
            all.Add(flash);flash.Configure(EffectsEnabled);
        }
        flashes=all.ToArray();
        foreach(var actor in actors){var cached=actor.GetComponent<JuiceActor>();if(cached==null)actor.AddComponent<JuiceActor>();else cached.Cache();}
        var camera=Camera.main;
        if(camera!=null)
        {
            cameraData=camera.GetUniversalAdditionalCameraData();originalPost=cameraData.renderPostProcessing;
            cameraData.renderPostProcessing=EffectsEnabled || originalPost;
            shake=camera.GetComponent<JuiceCameraShake>();if(shake==null)shake=camera.gameObject.AddComponent<JuiceCameraShake>();
        }
        var volumeObject=new GameObject("Juice URP Volume");SceneManager.MoveGameObjectToScene(volumeObject,scene);
        SceneVolume=volumeObject.AddComponent<Volume>();SceneVolume.isGlobal=true;SceneVolume.priority=25;SceneVolume.sharedProfile=Config.volumeProfile;SceneVolume.enabled=EffectsEnabled;
        if(scene.name==GameData.Current.winScene && camera!=null)Emit(JuiceEvent.Win,camera.transform.position+new Vector3(0,1,10));
    }
    void Update()
    {
        frames++;sampleTime+=Time.unscaledDeltaTime;
        if(sampleTime>=.5f){MeasuredFPS=frames/sampleTime;frames=0;sampleTime=0;}
        double now=Time.realtimeSinceStartupAsDouble;
        if(transition!=null && !paused && !appPaused && now>=transitionAt)
        {
            var action=transition;transition=null;CancelStop();action();return;
        }
        if(ownsStop && now>=stopUntil)CancelStop();
    }
    public static void SetPaused(bool value)
    {
        var j=Instance;if(j==null)return;j.paused=value;j.CancelStop();
        if(j.pool==null)return;
        foreach(var p in j.pool){if(value && p.isPlaying)p.Pause();else if(!value && p.isPaused)p.Play();}
    }
    public void SetEffects(bool value)
    {
        EffectsEnabled=value;
        if(!value){CancelStop();if(shake!=null)shake.ResetShake();foreach(var p in pool)p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
        foreach(var flash in flashes)if(flash!=null)flash.Configure(value);
        if(SceneVolume!=null)SceneVolume.enabled=value;
        if(cameraData!=null)cameraData.renderPostProcessing=value || originalPost;
        if(GameSession.Instance!=null && GameSession.Instance.UI!=null)GameSession.Instance.UI.RefreshEffectLabels();
    }
    public static void Emit(JuiceEvent effect,Vector3 position)
    {
        if(!Active || IsPaused)return;var j=Instance;
        var p=j.pool[j.next++%j.pool.Length];p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);p.transform.position=new Vector3(position.x,position.y,0);
        p.GetComponent<ParticleSystemRenderer>().enabled=effect!=JuiceEvent.Win;
        if(effect==JuiceEvent.Win)j.winOverlay.Bind(p,Camera.main);
        var main=p.main;var color=j.Config.hitColor;int count=12;
        switch(effect)
        {
            case JuiceEvent.Pickup:color=j.Config.pickupColor;count=10;break;
            case JuiceEvent.Death:color=j.Config.deathColor;count=22;break;
            case JuiceEvent.Landing:color=j.Config.dustColor;count=7;break;
            case JuiceEvent.Win:color=j.Config.pickupColor;count=40;break;
            case JuiceEvent.Jump:color=j.Config.dustColor;count=5;break;
            case JuiceEvent.Shot:count=3;break;
        }
        main.startColor=effect==JuiceEvent.Win?new ParticleSystem.MinMaxGradient(color,new Color(.2f,.9f,1)):new ParticleSystem.MinMaxGradient(color);
        main.startSpeed=effect==JuiceEvent.Landing || effect==JuiceEvent.Jump?new ParticleSystem.MinMaxCurve(.4f,1.3f):new ParticleSystem.MinMaxCurve(1.1f,3.2f);
        p.Play();p.Emit(Mathf.Min(count,j.Config.maxParticlesPerBurst));j.EmittedBursts++;j.LastEvent=effect;j.counts[(int)effect]++;
    }
    public static void Hit(GameObject victim,bool strong=false)
    {
        if(!Active || IsPaused)return;Emit(JuiceEvent.Hit,Center(victim));
        var actor=victim.GetComponent<JuiceActor>();if(actor!=null)actor.Flash();
        if(strong)
        {
            var j=Instance;if(j.shake!=null)j.shake.Trigger(j.Config.shakeSeconds,j.Config.shakeDistance);
            j.StopFor(j.Config.hitStopSeconds);
        }
    }
    public static Vector3 Center(GameObject victim){var body=victim.GetComponent<Collider2D>();return body!=null?body.bounds.center:victim.transform.position;}
    public static bool DeathTransition(GameObject victim,Action action)
    {
        if(!Active || IsPaused)return false;
        var j=Instance;if(j.transition!=null)return true;
        Emit(JuiceEvent.Death,Center(victim));
        foreach(var sprite in victim.GetComponentsInChildren<SpriteRenderer>())sprite.enabled=false;
        j.transition=action;j.transitionAt=Time.realtimeSinceStartupAsDouble+j.Config.deathTransitionSeconds;
        j.StopFor(j.Config.deathTransitionSeconds);return true;
    }
    void StopFor(float seconds)
    {
        if(paused || appPaused)return;
        ownsStop=true;stopUntil=Math.Max(stopUntil,Time.realtimeSinceStartupAsDouble+seconds);Time.timeScale=0;
    }
    void CancelStop(){if(!ownsStop)return;ownsStop=false;stopUntil=0;Time.timeScale=paused?0:1;}
    void OnApplicationPause(bool value){appPaused=value;CancelStop();if(!paused)Time.timeScale=1;}
    void OnEnable(){if(Config!=null && pool!=null)SetEffects(EffectsEnabled);}
    void OnDisable(){CancelStop();transition=null;if(pool!=null)foreach(var p in pool)p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(winOverlay!=null)winOverlay.Bind(null,null);if(shake!=null)shake.ResetShake();foreach(var flash in flashes)if(flash!=null)flash.Configure(false);if(SceneVolume!=null)SceneVolume.enabled=false;if(cameraData!=null)cameraData.renderPostProcessing=originalPost;}
    void OnDestroy(){SceneManager.sceneLoaded-=Loaded;if(Instance==this)Instance=null;}
}
