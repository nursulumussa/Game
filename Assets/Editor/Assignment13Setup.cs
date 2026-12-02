using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class Assignment13Setup
{
    [MenuItem("Mountain Adventure/Assignment 13/Prepare juice assets")]
    public static void Prepare()
    {
        const string folder="Assets/Resources/JuicePass/";
        AssetDatabase.Refresh();
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(folder+"HitFlash.shadergraph");
        if(shader==null || ShaderUtil.ShaderHasError(shader))throw new Exception("HitFlash Shader Graph did not compile.");
        var config=AssetDatabase.LoadAssetAtPath<JuiceSettings>(folder+"JuiceSettings.asset");
        if(config==null)
        {
            config=ScriptableObject.CreateInstance<JuiceSettings>();
            var flash=new Material(shader){name="Shared Hit Flash"};flash.SetFloat("_FlashAmount",0);AssetDatabase.CreateAsset(flash,folder+"HitFlash.mat");config.flashMaterial=flash;
            var texture=new Texture2D(32,32,TextureFormat.RGBA32,false){name="Soft circular spark",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                float radius=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(16,16))/16;
                texture.SetPixel(x,y,new Color(1,1,1,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,.95f,radius))));
            }
            texture.Apply();AssetDatabase.CreateAsset(texture,folder+"SparkTexture.asset");
            var particleShader=Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if(particleShader==null)throw new Exception("URP 2D sprite shader unavailable");
            var particles=new Material(particleShader){name="Shared Particle Material",mainTexture=texture};AssetDatabase.CreateAsset(particles,folder+"Particles.mat");config.particleMaterial=particles;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();profile.name="Mountain Adventure Juice Volume";
            AssetDatabase.CreateAsset(profile,folder+"JuiceVolume.asset");
            var bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.22f);bloom.threshold.Override(1.2f);bloom.scatter.Override(.55f);bloom.highQualityFiltering.Override(false);
            var color=profile.Add<ColorAdjustments>(true);color.postExposure.Override(.04f);color.contrast.Override(5);color.saturation.Override(5);
            var vignette=profile.Add<Vignette>(true);vignette.intensity.Override(.14f);vignette.smoothness.Override(.35f);
            foreach(var component in profile.components)AssetDatabase.AddObjectToAsset(component,profile);
            EditorUtility.SetDirty(profile);config.volumeProfile=profile;AssetDatabase.CreateAsset(config,folder+"JuiceSettings.asset");
        }
        var spark=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"SparkTexture.asset");
        for(int y=0;y<32;y++)for(int x=0;x<32;x++)
        {
            float radius=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(16,16))/16;
            spark.SetPixel(x,y,new Color(1,1,1,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,.95f,radius))));
        }
        spark.Apply();EditorUtility.SetDirty(spark);
        SessionState.SetBool("MountainAdventure.A13.RegressionFXOff",false);
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        Debug.Log("A13_PREPARED: shared Shader Graph, particle material and URP Volume; authored scenes untouched.");
    }
    [MenuItem("Mountain Adventure/Assignment 13/Build Android with Profiler support")]
    public static void Build()
    {
        SessionState.SetBool("MountainAdventure.A13.RegressionFXOff",false);
        string path=Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_A13_APK");
        if(string.IsNullOrEmpty(path)){Directory.CreateDirectory("Builds");path=Path.GetFullPath("Builds/MountainAdventure-Assignment13.apk");}
        PlayerSettings.bundleVersion="1.2";PlayerSettings.Android.bundleVersionCode=3;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=path,
            target=BuildTarget.Android,options=BuildOptions.Development|BuildOptions.ConnectWithProfiler});
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Assignment 13 Android build failed: "+report.summary.result);
        Debug.Log("A13_APK_BUILT "+path+"; Development Build with Profiler support, version 1.2/code 3.");
    }
    public static void OpenForReview()
    {
        SessionState.SetBool("MountainAdventure.A13.RegressionFXOff",false);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        Selection.activeObject=Resources.Load<JuiceSettings>("JuicePass/JuiceSettings");
    }
}
