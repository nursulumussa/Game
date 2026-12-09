using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[Serializable] public class TranslationRow {public string en,ru,kz;}
[Serializable] public class TranslationTable {public TranslationRow[] rows;}
public static class Language
{
    public static event Action Changed;
    static readonly Dictionary<string,TranslationRow> rows=new Dictionary<string,TranslationRow>();
    public static string Code {get;private set;}="en";
    public static Font Font=>Resources.Load<Font>("Release/NotoSans");
    static TMP_FontAsset tmp;
    public static TMP_FontAsset TMPFont=>tmp!=null?tmp:tmp=TMP_FontAsset.CreateFontAsset(Font);
    public static void Load(string code)
    {
        if(rows.Count==0){var data=JsonUtility.FromJson<TranslationTable>(Resources.Load<TextAsset>("Release/Translations").text);foreach(var row in data.rows)rows[row.en]=row;}
        Code=code=="kz" || code=="ru"?code:"en";Changed?.Invoke();
    }
    public static void Set(string code)
    {
        Load(code);var session=GameSession.Instance;if(session!=null){session.Save.settings.language=Code;session.Persist();}
    }
    public static string T(string source)
    {
        if(string.IsNullOrEmpty(source) || Code=="en")return source;
        if(rows.TryGetValue(source,out var row))return Code=="ru"?row.ru:row.kz;
        // Composed labels retain their numbers and reuse translated vocabulary.
        foreach(var key in Tokens)if(source.Contains(key) && rows.TryGetValue(key,out row))source=source.Replace(key,Code=="ru"?row.ru:row.kz);
        return source;
    }
    static readonly string[] Tokens={"MOUNTAIN ADVENTURE / LEVELS","Campaign complete","Continue finale / EnemyTrial","Replay finale / EnemyTrial","EnemyTrial / Practice","EnemyTrial / Finale","ENEMY TRAIL  /  TRY ","3 COINS + EXIT | FIRE defeats enemies | JUMP dodges attacks","DEFEAT THE BOSS","ENEMY TRIAL","Best score:","FINALE / ","Completed","Locked"," - Play","Coins:","Coins ","LEVEL ","GUARD","SHOOTER","CHARGER","Cooldown","WindUp","Recover","Return","Patrol","Chase","Attack","Scan","Aim","Shoot","Dash","TRY ","HP:"," s"};
}
public class LocalizedLabel : MonoBehaviour
{
    public string Source;
    void OnEnable(){Language.Changed+=Refresh;Refresh();}
    void OnDisable(){Language.Changed-=Refresh;}
    public void Refresh()
    {
        var text=GetComponent<UnityEngine.UI.Text>();if(text!=null){text.font=Language.Font;text.text=Language.T(Source);}
        var tmp=GetComponent<TMP_Text>();if(tmp!=null){tmp.font=Language.TMPFont;tmp.text=Language.T(Source);}
    }
}
