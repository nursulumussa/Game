using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ReleasePresentation : MonoBehaviour
{
    GameObject page;
    void Awake(){SceneManager.sceneLoaded+=Loaded;Language.Changed+=ApplyText;}
    void Loaded(Scene scene,LoadSceneMode mode){StartCoroutine(AfterScene(scene));}
    IEnumerator AfterScene(Scene scene)
    {
        yield return null;
        if(page!=null)Destroy(page);
        if(scene.name==GameData.Current.menuScene || scene.name==GameData.Current.winScene)
        {
            bool win=scene.name==GameData.Current.winScene;
            page=new GameObject("Release navigation",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(page,scene);
            page.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;page.GetComponent<Canvas>().sortingOrder=90;
            var scale=page.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1280,720);scale.matchWidthOrHeight=.5f;
            if(win)
            {
                var bg=Box(page.transform,Vector2.zero,new Vector2(5000,5000));bg.GetComponent<Image>().color=new Color(.035f,.17f,.23f);
                Label(page.transform,"Mountain Adventure",new Vector2(0,210),new Vector2(1000,100),56);
                Label(page.transform,"YOU WIN!",new Vector2(0,70),new Vector2(1000,110),70);
                Button(page.transform,"MAIN MENU",new Vector2(0,-100),new Vector2(500,80),()=>GameSession.Instance.Menu());
                // Keep the real win burst above the translated victory page.
                var overlay=JuiceEffects.Instance.GetComponentInChildren<JuiceWinParticles>();if(overlay!=null)overlay.canvas.sortingOrder=95;
            }
            Button(page.transform,"Settings",new Vector2(0,-210),new Vector2(300,55),()=>GameSession.Instance.UI.ShowSettings());
            Button(page.transform,"KZ",new Vector2(-145,300),new Vector2(120,50),()=>Language.Set("kz"));
            Button(page.transform,"RU",new Vector2(0,300),new Vector2(120,50),()=>Language.Set("ru"));
            Button(page.transform,"EN",new Vector2(145,300),new Vector2(120,50),()=>Language.Set("en"));
        }
        ApplyText();
    }
    void ApplyText()
    {
        foreach(var button in FindObjectsByType<UnityEngine.InputSystem.OnScreen.OnScreenButton>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            if((button.name!="JUMP" && button.name!="FIRE") || button.transform.Find("Translated control")!=null)continue;
            var rect=Box(button.transform,Vector2.zero,new Vector2(92,38));rect.name="Translated control";
            rect.GetComponent<Image>().color=new Color(.35f,.65f,.08f);rect.GetComponent<Image>().raycastTarget=false;
            Label(rect,button.name,Vector2.zero,new Vector2(92,38),18);
        }
        foreach(var text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            text.font=Language.TMPFont;
            if(text.GetComponent<LocalizedLabel>()!=null)continue;
            if(text.text=="PLAY" || text.text=="QUIT" || text.text=="MAIN MENU" || text.text=="JUMP" || text.text=="FIRE")
            {
                string source=text.text;
                var label=text.gameObject.AddComponent<LocalizedLabel>();label.Source=source;label.Refresh();
                // Original touch artwork contains English lettering: cover it with the live label.
                if(text.transform.parent.TryGetComponent<Image>(out var image))
                {image.sprite=null;image.color=new Color(.28f,.52f,.08f);text.color=Color.white;}
            }
        }
        foreach(var text in FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))text.font=Language.Font;
        foreach(var enemy in FindObjectsByType<EnemyAgent2D>(FindObjectsSortMode.None))enemy.RefreshStateLabel();
        var counter=FindFirstObjectByType<CoinCounter>();if(counter!=null)counter.UpdateText();
        var player=FindFirstObjectByType<PlayerHealth>();if(player!=null && player.healthText!=null)player.healthText.text=Language.T("HP:")+" "+player.currentHealth+"/"+player.maxHealth;
    }
    RectTransform Box(Transform parent,Vector2 position,Vector2 size)
    {
        var go=new GameObject("Panel",typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
        var rect=go.GetComponent<RectTransform>();rect.sizeDelta=size;rect.anchoredPosition=position;return rect;
    }
    void Label(Transform parent,string source,Vector2 position,Vector2 size,int fontSize)
    {
        var go=new GameObject(source,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
        var text=go.GetComponent<Text>();text.font=Language.Font;text.fontSize=fontSize;text.alignment=TextAnchor.MiddleCenter;text.color=Color.white;text.raycastTarget=false;
        text.rectTransform.sizeDelta=size;text.rectTransform.anchoredPosition=position;
        var label=go.AddComponent<LocalizedLabel>();label.Source=source;label.Refresh();
    }
    void Button(Transform parent,string text,Vector2 position,Vector2 size,UnityEngine.Events.UnityAction action)
    {
        var rect=Box(parent,position,size);rect.GetComponent<Image>().color=new Color(.15f,.36f,.25f);
        rect.gameObject.AddComponent<AudioButton>();var button=rect.gameObject.AddComponent<Button>();button.onClick.AddListener(action);Label(rect,text,Vector2.zero,size,24);
    }
    void OnDestroy(){SceneManager.sceneLoaded-=Loaded;Language.Changed-=ApplyText;}
}
