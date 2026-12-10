using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class IconApkBuild {
 public static void Build() {
  AssetDatabase.Refresh();
  var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Release/AppIcon.png");
  if(icon==null)throw new Exception("Icon missing");
  PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon},IconKind.Any);
  var kinds=PlayerSettings.GetSupportedIconKinds(UnityEditor.Build.NamedBuildTarget.Android);
  foreach(var kind in kinds) {
   var icons=PlayerSettings.GetPlatformIcons(UnityEditor.Build.NamedBuildTarget.Android,kind);
   foreach(var slot in icons) { slot.SetTexture(icon,0); if(slot.maxLayerCount>1)slot.SetTexture(icon,1); }
   PlayerSettings.SetPlatformIcons(UnityEditor.Build.NamedBuildTarget.Android,kind,icons);
  }
  PlayerSettings.Android.useCustomKeystore=false;
  EditorUserBuildSettings.buildAppBundle=false;
  ReleaseSettings.Current.projectilePoolingEnabled=true;EditorUtility.SetDirty(ReleaseSettings.Current);
  AssetDatabase.SaveAssets();
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=Environment.GetEnvironmentVariable("MOUNTAIN_ICON_APK"),target=BuildTarget.Android,options=BuildOptions.Development|BuildOptions.ConnectWithProfiler });
  if(report.summary.result!=BuildResult.Succeeded)throw new Exception("APK failed: "+report.summary.result);
  Debug.Log("ICON_APK_SUCCESS "+report.summary.outputPath);EditorApplication.Exit(0);
 }
}
