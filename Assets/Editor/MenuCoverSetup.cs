using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[InitializeOnLoad]
public static class MenuCoverSetup
{
    const string Key="MountainAdventure.MenuCover.";
    static double next;
    static MenuCoverSetup(){if(SessionState.GetBool(Key+"Review",false))Hook();if(SessionState.GetBool(Key+"Finish",false))EditorApplication.delayCall+=Finish;}
    public static void Run()
    {
        const string path="Assets/Art/MenuCover-v2.png";
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.mipmapEnabled=false;importer.maxTextureSize=2048;importer.SaveAndReimport();
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var image=UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(i=>i.name=="MenuBackground");
        image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);image.preserveAspect=true;image.raycastTarget=false;image.color=Color.white;
        var rect=image.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
        var existing=image.transform.parent.Find("Cover letterbox");
        if(existing==null)
        {
            var go=new GameObject("Cover letterbox",typeof(RectTransform),typeof(Image));go.transform.SetParent(image.transform.parent,false);go.transform.SetAsFirstSibling();
            var fill=go.GetComponent<Image>();fill.color=new Color(.035f,.12f,.17f);fill.raycastTarget=false;
            var r=go.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
        }
        foreach(var sprite in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(sprite.name=="Background")sprite.enabled=false;
        foreach(var button in UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            if(button.name!="PlayButton" && button.name!="QuitButton")continue;
            var r=button.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.73f,button.name=="PlayButton"?.35f:.21f);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.sizeDelta=new Vector2(350,100);
            if(button.onClick.GetPersistentEventCount()==0)throw new Exception("Original button callback missing");
            var text=button.GetComponentInChildren<TMP_Text>();text.fontSize=48;text.enableAutoSizing=true;text.fontSizeMin=30;text.fontSizeMax=48;
            if(button.GetComponent<Outline>()==null){var outline=button.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.95f,.71f,.12f);outline.effectDistance=new Vector2(3,-3);}
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        SessionState.SetString(Key+"Save",File.Exists(SaveStore.PathForSave)?Convert.ToBase64String(File.ReadAllBytes(SaveStore.PathForSave)):"MISSING");
        SessionState.SetBool("MountainAdventure.A14.SkipEditorAds",true);SessionState.SetInt(Key+"Stage",0);SessionState.SetBool(Key+"Review",true);Hook();EditorApplication.isPlaying=true;
    }
    static void Hook(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;next=EditorApplication.timeSinceStartup+3;}
    static void Tick()
    {
        if(!EditorApplication.isPlaying || EditorApplication.isCompiling || EditorApplication.timeSinceStartup<next || GameSession.Instance==null)return;
        try
        {
            int stage=SessionState.GetInt(Key+"Stage",0);
            if(stage==0)
            {
                var button=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b=>b.name=="PlayButton");
                if(button.GetComponentInChildren<LocalizedLabel>()==null)throw new Exception("PLAY is not an independent localized UI button");
                Language.Set("en");typeof(Assignment14Verification).GetMethod("Capture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{"menu-cover-en"});
                Language.Set("ru");typeof(Assignment14Verification).GetMethod("Capture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{"menu-cover-ru"});
                Language.Set("kz");typeof(Assignment14Verification).GetMethod("Capture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{"menu-cover-kz"});
                button.onClick.Invoke();
            }
            else
            {
                if(!UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Any(b=>b.name=="Back" && b.gameObject.activeInHierarchy))throw new Exception("PLAY did not open level selection");
                Debug.Log("MENU_COVER_PASS: new background, independent PLAY/QUIT callbacks, three localized menu renders and real PLAY navigation.");
                SessionState.SetBool(Key+"Review",false);SessionState.SetBool(Key+"Finish",true);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;return;
            }
            SessionState.SetInt(Key+"Stage",stage+1);next=EditorApplication.timeSinceStartup+3;
        }
        catch(Exception error){Debug.LogException(error);SessionState.SetBool(Key+"Review",false);SessionState.SetBool(Key+"Finish",true);SessionState.SetBool(Key+"Failed",true);EditorApplication.isPlaying=false;}
    }
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Key+"Finish",false))EditorApplication.delayCall+=Finish;}
    static void Finish()
    {
        if(EditorApplication.isPlaying)return;SessionState.SetBool(Key+"Finish",false);var saved=SessionState.GetString(Key+"Save","MISSING");if(saved!="MISSING")File.WriteAllBytes(SaveStore.PathForSave,Convert.FromBase64String(saved));
        if(SessionState.GetBool(Key+"Failed",false)){EditorApplication.Exit(1);return;}
        if(Environment.GetEnvironmentVariable("MOUNTAIN_ADVENTURE_MENU_BUILD")=="1")Assignment14Setup.Build();else EditorApplication.Exit(0);
    }
}
