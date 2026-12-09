using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class Assignment14Setup
{
    public static void EnsureAssets()
    {
        if(AssetDatabase.LoadAssetAtPath<ReleaseSettings>("Assets/Resources/Release/ReleaseSettings.asset")==null)
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ReleaseSettings>(),"Assets/Resources/Release/ReleaseSettings.asset");
        var config=AssetDatabase.LoadAssetAtPath<ReleaseSettings>("Assets/Resources/Release/ReleaseSettings.asset");config.projectilePoolingEnabled=true;EditorUtility.SetDirty(config);
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Release/AppIcon.png");
        if(icon!=null)PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon},IconKind.Any);
        AssetDatabase.SaveAssets();
    }
    public static void Prepare()
    {
        EnsureAssets();
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings")).First(t=>t!=null);
        var settings=type.GetMethod("LoadInstance",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null) as UnityEngine.Object;
        var serialized=new SerializedObject(settings);
        serialized.FindProperty("adMobAndroidAppId").stringValue="ca-app-pub-3940256099942544~3347511713";
        serialized.FindProperty("adMobIOSAppId").stringValue="ca-app-pub-3940256099942544~1458002511";
        serialized.ApplyModifiedPropertiesWithoutUndo();
        PlayerSettings.bundleVersion="1.3";PlayerSettings.Android.bundleVersionCode=4;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel25;
        AssetDatabase.SaveAssets();Debug.Log("A14_PREPARED official SDK and Google sample app IDs; version 1.3/code 4");
        EditorApplication.Exit(0);
    }
    public static void Build()
    {
        string output=Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_A14_OUTPUT");
        if(string.IsNullOrEmpty(output))throw new Exception("A14 output directory missing");Directory.CreateDirectory(output);
        string key=Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_KEYSTORE");
        string pass=Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_KEYPASS");
        if(string.IsNullOrEmpty(key) || string.IsNullOrEmpty(pass))throw new Exception("Private release signing credentials missing");
        PlayerSettings.Android.useCustomKeystore=true;PlayerSettings.Android.keystoreName=key;PlayerSettings.Android.keystorePass=pass;
        PlayerSettings.Android.keyaliasName="mountainadventure";PlayerSettings.Android.keyaliasPass=pass;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.bundleVersion="1.3";PlayerSettings.Android.bundleVersionCode=4;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        try
        {
            foreach(bool bundle in new[]{true,false})
            {
                // Store bundle uses the private upload key; development APK keeps the
                // previous debug certificate so installing it preserves existing saves.
                PlayerSettings.Android.useCustomKeystore=bundle;
                EditorUserBuildSettings.buildAppBundle=bundle;
                string path=Path.Combine(output,"MountainAdventure-Assignment14-15."+(bundle?"aab":"apk"));
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=path,target=BuildTarget.Android,options=bundle?BuildOptions.None:BuildOptions.Development|BuildOptions.ConnectWithProfiler});
                if(report.summary.result!=BuildResult.Succeeded)throw new Exception("A14 build failed: "+report.summary.result);
                Debug.Log("A14_BUILD_SUCCESS "+path);
            }
            var config=ReleaseSettings.Current;config.projectilePoolingEnabled=false;EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();
            PlayerSettings.bundleVersion="1.3-baseline";EditorUserBuildSettings.buildAppBundle=false;PlayerSettings.Android.useCustomKeystore=false;
            string baseline=Path.Combine(output,"ProfilerBaseline-PoolingOFF.apk");
            var baselineReport=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=baseline,target=BuildTarget.Android,options=BuildOptions.Development|BuildOptions.ConnectWithProfiler});
            if(baselineReport.summary.result!=BuildResult.Succeeded)throw new Exception("Profiler baseline APK failed");
            Debug.Log("A14_BASELINE_SUCCESS "+baseline);
        }
        finally
        {
            ReleaseSettings.Current.projectilePoolingEnabled=true;EditorUtility.SetDirty(ReleaseSettings.Current);PlayerSettings.bundleVersion="1.3";
            PlayerSettings.Android.keystorePass="";PlayerSettings.Android.keyaliasPass="";PlayerSettings.Android.keystoreName="";PlayerSettings.Android.keyaliasName="";PlayerSettings.Android.useCustomKeystore=false;AssetDatabase.SaveAssets();
        }
        EditorApplication.Exit(0);
    }
}
