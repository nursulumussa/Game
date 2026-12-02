using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class Assignment13Verification
{
    const string Key="MountainAdventure.A13.";
    static readonly BindingFlags Hidden=BindingFlags.NonPublic|BindingFlags.Instance;
    static double next;
    static bool busy;
    static int errors,landingBefore;
    static Vector2 playerStart;
    static JuiceEffects original;
    static Assignment13Verification()
    {
        if(SessionState.GetBool(Key+"Running",false))Hook();
        if(SessionState.GetBool(Key+"Restore",false))EditorApplication.delayCall+=Restore;
    }
    static void Hook()
    {
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;
        Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;next=EditorApplication.timeSinceStartup+2;
    }
    static void Log(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception)errors++;}
    static void Check(bool condition,string text){if(!condition)throw new Exception(text);Debug.Log("A13_PASS "+text);}
    public static void CreateEditorPreviews()
    {
        SessionState.SetBool(Key+"ReviewOnly",true);
        Run();
    }
    [MenuItem("Mountain Adventure/Assignment 13/Verify effects and regression (closes Editor)")]
    public static void Run()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before verification.");
        Assignment13Setup.Prepare();
        SessionState.SetBool("MountainAdventure.A13.RegressionFXOff",false);
        var c=Resources.Load<JuiceSettings>("JuicePass/JuiceSettings");
        Check(c!=null && c.flashMaterial!=null && c.particleMaterial!=null,"Shared effect assets exist");
        Check(c.flashMaterial.HasProperty("_FlashAmount") && !ShaderUtil.ShaderHasError(c.flashMaterial.shader),"The real Sprite Shader Graph compiles and exposes Flash Amount");
        Check(c.volumeProfile.TryGet<Bloom>(out var bloom) && bloom.intensity.overrideState && bloom.intensity.value>0,"URP Volume has enabled bloom");
        Check(c.volumeProfile.TryGet<ColorAdjustments>(out var color) && color.saturation.overrideState,"URP Volume has color adjustments");
        Check(c.volumeProfile.TryGet<Vignette>(out var vignette) && vignette.intensity.overrideState,"URP Volume has vignette");
        Check(c.hitStopSeconds>=.04f && c.hitStopSeconds<=.06f,"Hit stop is approximately 0.05 seconds");
        Check(c.shakeDistance<=.1f && c.poolSize==12 && c.maxParticlesPerBurst==40,"Subtle shake and bounded 480-particle budget");
        SessionState.SetString(Key+"OldSave",File.Exists(SaveStore.PathForSave)?Convert.ToBase64String(File.ReadAllBytes(SaveStore.PathForSave)):"MISSING");
        SessionState.SetBool(Key+"Running",true);SessionState.SetInt(Key+"Stage",0);SessionState.SetFloat(Key+"Started",(float)EditorApplication.timeSinceStartup);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");Hook();EditorApplication.isPlaying=true;
    }
    static void Capture(string name)
    {
        string folder=Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_REVIEW");if(string.IsNullOrEmpty(folder))return;Directory.CreateDirectory(folder);
        var camera=Camera.main;var target=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32);target.Create();
        var previous=camera.targetTexture;var active=RenderTexture.active;float aspect=camera.aspect;float time=Time.timeScale;
        var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c=>c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
        var cameras=canvases.Select(c=>c.worldCamera).ToArray();var distances=canvases.Select(c=>c.planeDistance).ToArray();Texture2D image=null;
        try
        {
            Time.timeScale=0;camera.targetTexture=target;camera.aspect=1280f/720;
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
            Canvas.ForceUpdateCanvases();
            if(name=="Editor-win")
            {
                var graphic=JuiceEffects.Instance.GetComponentInChildren<JuiceWinParticles>();var mesh=new Mesh();graphic.canvasRenderer.GetMesh(mesh);
                Debug.Log("A13_WIN_UI_MESH vertices="+mesh.vertexCount+" bounds="+mesh.bounds+" cull="+graphic.canvasRenderer.cull+" alpha="+graphic.canvasRenderer.GetInheritedAlpha()+" order="+graphic.canvas.sortingOrder);
                Check(mesh.vertexCount>0,"Victory particles produce a visible UI mesh above the original background");UnityEngine.Object.DestroyImmediate(mesh);
            }
            RenderPipeline.SubmitRenderRequest(camera,new RenderPipeline.StandardRequest{destination=target});
            RenderTexture.active=target;image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());
            Debug.Log("A13_EDITOR_RENDER "+name+"; actual Unity camera render, not a phone screenshot.");
        }
        finally
        {
            for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=RenderMode.ScreenSpaceOverlay;canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];}
            camera.targetTexture=previous;camera.aspect=aspect;RenderTexture.active=active;Time.timeScale=time;target.Release();UnityEngine.Object.DestroyImmediate(target);if(image!=null)UnityEngine.Object.DestroyImmediate(image);
        }
    }
    static void Tick()
    {
        if(!SessionState.GetBool(Key+"Running",false) || !EditorApplication.isPlaying || EditorApplication.isCompiling || busy || EditorApplication.timeSinceStartup<next)return;
        next=EditorApplication.timeSinceStartup+2;
        if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Started",0)>240){Finish(false);return;}
        var j=JuiceEffects.Instance;var s=GameSession.Instance;if(j==null || s==null)return;
        busy=true;
        try
        {
            switch(SessionState.GetInt(Key+"Stage",0))
            {
                case 0:
                    original=j;Check(j.EffectsEnabled && j.SceneVolume.enabled,"Effects and URP Volume start enabled");
                    Check(Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing,"Camera post-processing is enabled at runtime");
                    Check(j.GetComponentsInChildren<ParticleSystem>().Length==12,"Exactly twelve reusable burst systems");
                    Check(j.MeasuredFPS>0,"FPS counter measures unscaled rendered frames");s.StartLevel(1);break;
                case 1:
                {
                    Check(j==original,"Juice manager survives scene changes");
                    var player=UnityEngine.Object.FindFirstObjectByType<PlayerController>();
                    playerStart=player.GetComponent<Rigidbody2D>().position;
                    var sprite=player.GetComponent<SpriteRenderer>();
                    Check(sprite.sharedMaterial==j.Config.flashMaterial,"Player uses the actual Shader Graph material");
                    var material=sprite.sharedMaterial;
                    for(int i=0;i<60;i++)JuiceEffects.Hit(player.gameObject);
                    Check(sprite.sharedMaterial==material,"Repeated hits reuse one shared material");
                    Check(j.GetComponentsInChildren<ParticleSystem>().Length==12 && j.GetComponentsInChildren<ParticleSystem>().All(p=>p.main.maxParticles<=40),"Repeated bursts cannot grow the system or particle budget");
                    JuiceEffects.Hit(player.gameObject,true);
                    var block=new MaterialPropertyBlock();sprite.GetPropertyBlock(block);
                    Check(block.GetFloat("_FlashAmount")>.99f,"Hit flash is driven by MaterialPropertyBlock");
                    Check(Time.timeScale==0 && JuiceEffects.IsTransientFreeze,"Strong hit begins a controlled hit stop");
                    var camera=Camera.main.transform;var start=camera.localPosition;var shake=camera.GetComponent<JuiceCameraShake>();shake.SendMessage("LateUpdate");
                    Check(Vector3.Distance(start,camera.localPosition)<=.15f,"Strong hit camera displacement is bounded");
                    shake.ResetShake();Check(Vector3.Distance(start,camera.localPosition)<.001f,"Camera shake restores its original position");break;
                }
                case 2:
                    Check(Time.timeScale==1 && !JuiceEffects.IsTransientFreeze,"Hit stop automatically restores normal time");
                    Check(!AdventureAudio.Instance.IsPaused,"Transient hit stop does not activate the music pause snapshot");
                    JuiceEffects.Hit(UnityEngine.Object.FindFirstObjectByType<PlayerController>().gameObject,true);s.UI.ShowSettings();break;
                case 3:
                    Check(Time.timeScale==0 && JuiceEffects.IsPaused && !JuiceEffects.IsTransientFreeze,"Opening Settings during hit stop keeps an intentional pause");
                    Check(AdventureAudio.Instance.IsPaused,"Settings still activates the existing audio Paused snapshot");
                    s.UI.ShowGame();Check(Time.timeScale==1 && !JuiceEffects.IsPaused,"Closing Settings restores gameplay");
                    j.SetEffects(false);int before=j.EmittedBursts;JuiceEffects.Hit(UnityEngine.Object.FindFirstObjectByType<PlayerController>().gameObject,true);
                    Check(!j.SceneVolume.enabled && j.EmittedBursts==before && Time.timeScale==1,"FX OFF disables post effects, bursts and hit stop");
                    Check(UnityEngine.Object.FindFirstObjectByType<PlayerController>().GetComponent<SpriteRenderer>().sharedMaterial!=j.Config.flashMaterial,"FX OFF restores the original sprite material");
                    j.SetEffects(true);break;
                case 4:
                {
                    var player=UnityEngine.Object.FindFirstObjectByType<PlayerController>();var body=player.GetComponent<Rigidbody2D>();
                    var ground=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Where(c=>c.CompareTag("GroundSurface") && !c.isTrigger && c.bounds.min.x<body.position.x && c.bounds.max.x>body.position.x).OrderBy(c=>Mathf.Abs(c.bounds.max.y-body.position.y)).First();
                    landingBefore=j.Count(JuiceEvent.Landing);body.position=new Vector2(body.position.x,ground.bounds.max.y+player.GetComponent<Collider2D>().bounds.extents.y+1.5f);body.linearVelocity=new Vector2(0,-2);Physics2D.SyncTransforms();break;
                }
                case 5:
                {
                    Check(j.Count(JuiceEvent.Landing)>landingBefore,"Real collision with authored ground triggers landing dust");
                    var player=UnityEngine.Object.FindFirstObjectByType<PlayerController>();var body=player.GetComponent<Rigidbody2D>();body.position=playerStart;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
                    int picked=j.Count(JuiceEvent.Pickup);var coin=UnityEngine.Object.FindFirstObjectByType<Coin>();typeof(Coin).GetMethod("OnTriggerEnter2D",Hidden).Invoke(coin,new object[]{player.GetComponent<Collider2D>()});
                    Check(j.Count(JuiceEvent.Pickup)==picked+1,"Actual coin pickup emits a pickup burst");
                    j.SetEffects(false);Time.timeScale=0;Capture("Editor-before");
                    j.SetEffects(true);JuiceEffects.Hit(player.gameObject,true);
                    foreach(var p in j.GetComponentsInChildren<ParticleSystem>())if(p.IsAlive())p.Simulate(.04f,true,false);
                    JuiceEffects.SetPaused(true);Time.timeScale=0;Capture("Editor-after");
                    JuiceEffects.SetPaused(false);Time.timeScale=1;
                    Check(j.SceneVolume.enabled,"FX ON restores particles, shader and post-processing for comparison");
                    SceneManager.LoadScene(s.Config.winScene);break;
                }
                case 6:
                    Check(SceneManager.GetActiveScene().name==s.Config.winScene && j.Count(JuiceEvent.Win)>0,"Actual victory scene triggers win particles");
                    Check(j.GetComponentInChildren<JuiceWinParticles>().raycastTarget==false,"Victory particles never intercept UI controls");
                    JuiceEffects.Emit(JuiceEvent.Win,Camera.main.transform.position+new Vector3(0,1,10));
                    foreach(var p in j.GetComponentsInChildren<ParticleSystem>())if(p.IsAlive())p.Simulate(.08f,true,false);
                    Capture("Editor-win");s.StartTrial();break;
                case 7:
                    Check(s.IsTrial && UnityEngine.Object.FindObjectsByType<EnemyAgent2D>(FindObjectsSortMode.None).Length==3,"The original three-enemy arena is retained");break;
                case 8:
                {
                    var enemy=UnityEngine.Object.FindFirstObjectByType<EnemyHealth2D>();typeof(EnemyHealth2D).GetField("currentHealth",Hidden).SetValue(enemy,1);
                    var player=UnityEngine.Object.FindFirstObjectByType<PlayerController>();var prefab=player.GetComponent<Shooter>().bulletPrefab;
                    var bullet=UnityEngine.Object.Instantiate(prefab,enemy.transform.position,Quaternion.identity);bullet.name="Bullet A13 verification";
                    int deaths=j.Count(JuiceEvent.Death);typeof(EnemyHealth2D).GetMethod("OnTriggerEnter2D",Hidden).Invoke(enemy,new object[]{bullet.GetComponent<Collider2D>()});
                    Check(j.Count(JuiceEvent.Death)==deaths+1,"Lethal bullet hit on an original enemy produces death particles");break;
                }
                case 9:
                {
                    var player=UnityEngine.Object.FindFirstObjectByType<PlayerController>();
                    var health=player.GetComponent<PlayerHealth>();typeof(PlayerHealth).GetField("invincible",Hidden).SetValue(health,false);health.currentHealth=health.maxHealth;health.TakeDamage(1);
                    Check(player.GetComponent<SpriteRenderer>().enabled,"Actual player damage leaves the shader flash visible before invulnerability blinking");
                    j.enabled=false;
                    Check(Time.timeScale==1 && !JuiceEffects.IsTransientFreeze,"Disabling the effect manager cannot leave time frozen");
                    j.enabled=true;Check(j.SceneVolume.enabled,"Re-enabling the effect manager restores its volume");
                    JuiceEffects.Hit(player.gameObject,true);typeof(JuiceEffects).GetMethod("OnApplicationPause",Hidden).Invoke(j,new object[]{true});
                    Check(Time.timeScale==1 && !JuiceEffects.IsTransientFreeze,"Application pause safely releases transient hit stop");
                    typeof(JuiceEffects).GetMethod("OnApplicationPause",Hidden).Invoke(j,new object[]{false});break;
                }
                case 10:
                {
                    var health=UnityEngine.Object.FindFirstObjectByType<PlayerHealth>();typeof(PlayerHealth).GetField("invincible",Hidden).SetValue(health,false);health.TakeDamage(health.currentHealth);
                    Check(j.TransitionPending && JuiceEffects.IsTransientFreeze && Time.timeScale==0,"Player death displays a short burst before its original scene restart");break;
                }
                case 11:
                    Check(SceneManager.GetActiveScene().name=="EnemyTrial" && !j.TransitionPending && Time.timeScale==1,"Death transition reloads the original scene and always restores time");
                    Check(j==original && AdventureAudio.Instance!=null,"Persistent effects and audio survive death and scene changes");
                    Check(errors==0,"No runtime errors during juice checks");Finish(true);return;
            }
            SessionState.SetInt(Key+"Stage",SessionState.GetInt(Key+"Stage",0)+1);SessionState.SetFloat(Key+"Started",(float)EditorApplication.timeSinceStartup);
            next=EditorApplication.timeSinceStartup+2;
        }
        catch(Exception e){Debug.LogException(e);Finish(false);}
        finally{busy=false;}
    }
    static void Finish(bool success)
    {
        SessionState.SetBool(Key+"Running",false);SessionState.SetBool(Key+"Restore",true);SessionState.SetBool(Key+"Success",success);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
    }
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Key+"Restore",false))EditorApplication.delayCall+=Restore;}
    static void Restore()
    {
        if(EditorApplication.isPlaying)return;SessionState.SetBool(Key+"Restore",false);
        var old=SessionState.GetString(Key+"OldSave","MISSING");if(old=="MISSING"){if(File.Exists(SaveStore.PathForSave))File.Delete(SaveStore.PathForSave);}else File.WriteAllBytes(SaveStore.PathForSave,Convert.FromBase64String(old));
        if(!SessionState.GetBool(Key+"Success",false)){Debug.Log("A13_JUICE_CHECKS_FAILED");EditorApplication.Exit(1);return;}
        Debug.Log("A13_JUICE_CHECKS_PASSED");
        if(SessionState.GetBool(Key+"ReviewOnly",false))
        {
            SessionState.SetBool(Key+"ReviewOnly",false);
            if(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_A13_APK")))Assignment13Setup.Build();
            EditorApplication.Exit(0);return;
        }
        Environment.SetEnvironmentVariable("MOUNTAIN_ADVENTURE_REVIEW",null);
        SessionState.SetBool("MountainAdventure.A13.RegressionFXOff",true);
        Assignment12Verification.Run();
    }
}
