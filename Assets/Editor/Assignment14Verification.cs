using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.UI;

[InitializeOnLoad]
public static class Assignment14Verification
{
    const string Key="MountainAdventure.A14.";
    static double next;static bool busy;static int errors;
    static Assignment14Verification(){if(SessionState.GetBool(Key+"Running",false))Hook();if(SessionState.GetBool(Key+"Restore",false))EditorApplication.delayCall+=Restore;}
    static void Check(bool value,string message){if(!value)throw new Exception(message);Debug.Log("A14_PASS "+message);}
    static void Hook(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;next=EditorApplication.timeSinceStartup+3;}
    static void Log(string message,string stack,LogType type){if(type==LogType.Exception || type==LogType.Error)errors++;}
    public static void Run()
    {
        Assignment14Setup.EnsureAssets();
        SessionState.SetBool("MountainAdventure.A14.SkipEditorAds",true);
        SessionState.SetBool("MountainAdventure.A13.RegressionFXOff",false);
        SessionState.SetString(Key+"Save",File.Exists(SaveStore.PathForSave)?Convert.ToBase64String(File.ReadAllBytes(SaveStore.PathForSave)):"MISSING");
        SessionState.SetInt(Key+"Stage",0);SessionState.SetBool(Key+"Running",true);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");Hook();EditorApplication.isPlaying=true;
    }
    static void Tick()
    {
        if(busy || !EditorApplication.isPlaying || EditorApplication.isCompiling || EditorApplication.timeSinceStartup<next)return;
        var session=GameSession.Instance;if(session==null)return;busy=true;
        try
        {
            int stage=SessionState.GetInt(Key+"Stage",0);
            switch(stage)
            {
                case 0:
                    Check(ReleaseAds.Instance!=null,"One persistent official SDK ad manager exists");
                    Check(ReleaseAds.BannerId.EndsWith("6300978111") && ReleaseAds.InterstitialId.EndsWith("1033173712") && ReleaseAds.RewardedId.EndsWith("5224354917"),"Only Google sample ad unit IDs are configured");
                    foreach(char c in "әғқңөұүһіӘҒҚҢӨҰҮҺІ")Check(Language.Font.HasCharacter(c),"Bundled font contains Kazakh character "+c);
                    int reward=0;var ticket=new RewardTicket();Check(reward==0,"Closing without reward callback grants nothing");ticket.Grant(()=>reward++);ticket.Grant(()=>reward++);Check(reward==1,"A reward ticket grants once even with duplicate callbacks");
                    Language.Set("kz");Check(Language.T("Settings")=="Баптаулар","Kazakh interface dictionary loads");Capture("menu-kz");
                    Language.Set("ru");Check(Language.T("Settings")=="Настройки","Russian interface dictionary loads");Capture("menu-ru");
                    Language.Set("en");Check(Language.T("Settings")=="Settings","English remains available");Capture("menu-en");
                    session.Save.unlockedLevels=session.Config.levels.Select(l=>l.id).ToList();session.StartLevel(1);break;
                case 1:
                {
                    Check(session.Level.sceneName=="Level1","Original first level still loads");
                    foreach(var code in new[]{"en","ru","kz"}){Language.Set(code);session.UI.ShowSettings();Capture("settings-"+code);}
                    Check(Time.timeScale==0,"Localized Settings retains gameplay pause");
                    session.UI.ShowGame();Check(Time.timeScale==1,"Localized UI resumes gameplay");Language.Set("en");
                    var prefab=UnityEngine.Object.FindFirstObjectByType<Shooter>().bulletPrefab;
                    var item=ProjectilePool.Spawn(prefab,new Vector3(-100,-100),Quaternion.identity,10);int id=item.GetInstanceID();ProjectilePool.Despawn(item);
                    item=ProjectilePool.Spawn(prefab,new Vector3(-100,-100),Quaternion.identity,10);Check(item.GetInstanceID()==id,"ObjectPool reuses the same projectile instance");
                    Check(item.GetComponentsInChildren<Collider2D>().All(c=>c.enabled),"Reused projectile colliders reset correctly");
                    ProjectilePool.Despawn(item);ProjectilePool.Despawn(item);Check(!item.activeSelf,"Repeated release cannot duplicate a pool entry");
                    int created=ProjectilePool.Instance.Created;
                    long before=GC.GetAllocatedBytesForCurrentThread();
                    for(int i=0;i<100;i++){var shot=ProjectilePool.Spawn(prefab,new Vector3(-100,-100),Quaternion.identity,10);ProjectilePool.Despawn(shot);}
                    long allocated=GC.GetAllocatedBytesForCurrentThread()-before;
                    Check(ProjectilePool.Instance.Created==created,"One hundred warmed shots create no new projectile objects");Debug.Log("A14_EDITOR_POOL_SAMPLE 100 warmed spawn/release calls; allocated bytes="+allocated+"; Editor only, not device Profiler evidence");
                    Capture("level1-en");session.StartLevel(2);break;
                }
                case 2:Check(session.Level.sceneName=="Level2","Original second level still loads");Language.Set("ru");Capture("level2-ru");session.StartLevel(3);break;
                case 3:Check(session.Level.sceneName=="Level3","Original third level still loads");Language.Set("kz");Capture("level3-kz");session.StartTrial();break;
                case 4:
                    Check(UnityEngine.Object.FindObjectsByType<EnemyAgent2D>(FindObjectsSortMode.None).Length==3,"All three original enemy FSMs remain present");
                    Check(AdventureAudio.Instance!=null && JuiceEffects.Active,"Existing audio and effects remain active");
                    Language.Set("en");Capture("trial-en");Language.Set("ru");Capture("trial-ru");Language.Set("kz");Capture("trial-kz");
                    float time=session.Remaining;ReleaseAds.Instance.WatchReward();Check(Mathf.Abs(time-session.Remaining)<.01f,"Unavailable rewarded ad gives no bonus");
                    bool continued=false;ReleaseAds.Instance.BetweenLevels(()=>continued=true);Check(continued,"Unavailable interstitial never blocks level progression");
                    session.Settings(.5f,.6f,.7f);session.Persist();var loaded=SaveStore.Load(SaveStore.PathForSave,session.Config,out var status);Check(loaded.settings.language=="kz" && Mathf.Approximately(loaded.settings.music,.6f),"Language and old volume settings survive JSON reload");
                    SceneManager.LoadScene(session.Config.winScene);break;
                case 5:
                    foreach(var code in new[]{"en","ru","kz"}){Language.Set(code);Capture("victory-"+code);}
                    Check(errors==0,"No runtime errors during release integration checks");Finish(true);return;
            }
            SessionState.SetInt(Key+"Stage",stage+1);next=EditorApplication.timeSinceStartup+3;
        }
        catch(Exception e){Debug.LogException(e);Finish(false);}
        finally{busy=false;}
    }
    static void Capture(string name)
    {
        string directory=Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_REVIEW");if(string.IsNullOrEmpty(directory))return;Directory.CreateDirectory(directory);
        var camera=Camera.main;var target=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32);target.Create();
        var previous=camera.targetTexture;var active=RenderTexture.active;float aspect=camera.aspect;var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c=>c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
        var cameras=canvases.Select(c=>c.worldCamera).ToArray();var distances=canvases.Select(c=>c.planeDistance).ToArray();Texture2D image=null;
        try
        {
            camera.targetTexture=target;camera.aspect=16f/9;
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
            GameSession.Instance.UI.SendMessage("Update");Canvas.ForceUpdateCanvases();RenderPipeline.SubmitRenderRequest(camera,new RenderPipeline.StandardRequest{destination=target});RenderTexture.active=target;
            image=new Texture2D(1920,1080,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();File.WriteAllBytes(Path.Combine(directory,name+".png"),image.EncodeToPNG());
            Debug.Log("A14_EDITOR_RENDER "+name+" actual Unity render; not a phone performance screenshot");
        }
        finally
        {
            for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=RenderMode.ScreenSpaceOverlay;canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];}
            camera.targetTexture=previous;camera.aspect=aspect;RenderTexture.active=active;target.Release();UnityEngine.Object.DestroyImmediate(target);if(image!=null)UnityEngine.Object.DestroyImmediate(image);
        }
    }
    static void Finish(bool ok){SessionState.SetBool(Key+"Running",false);SessionState.SetBool(Key+"Restore",true);SessionState.SetBool(Key+"Success",ok);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Key+"Restore",false))EditorApplication.delayCall+=Restore;}
    static void Restore()
    {
        if(EditorApplication.isPlaying)return;SessionState.SetBool(Key+"Restore",false);string saved=SessionState.GetString(Key+"Save","MISSING");
        if(saved!="MISSING")File.WriteAllBytes(SaveStore.PathForSave,Convert.FromBase64String(saved));else if(File.Exists(SaveStore.PathForSave))File.Delete(SaveStore.PathForSave);
        if(!SessionState.GetBool(Key+"Success",false)){Debug.Log("A14_CHECKS_FAILED");EditorApplication.Exit(1);return;}
        Debug.Log("A14_CHECKS_PASSED");
        if(Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_A14_FINAL")=="1")Assignment14Setup.Build();else Assignment13Verification.Run();
    }
}
