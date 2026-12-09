using System;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only Google's sample app/ad units are used in this assignment build.
public class ReleaseAds : MonoBehaviour
{
    public const string BannerId="ca-app-pub-3940256099942544/6300978111";
    public const string InterstitialId="ca-app-pub-3940256099942544/1033173712";
    public const string RewardedId="ca-app-pub-3940256099942544/5224354917";
    public const string PrivacyUrl="https://github.com/nursulumussa/Game/blob/main/Documentation/PRIVACY.md";
    public static ReleaseAds Instance {get;private set;}
    public bool RewardReady=>rewarded!=null && rewarded.CanShowAd();
    public string Status {get;private set;}="Ads loading";
    BannerView banner;InterstitialAd interstitial;RewardedAd rewarded;
    Action afterAd;bool busy,initialised,loadingInterstitial,loadingRewarded;float previousScale;bool previousAudioPause;
    double nextInterstitial;float retryAt;
    public int RewardsGranted {get;private set;}
    public static void Ensure(){if(Instance==null)new GameObject("Release test ads").AddComponent<ReleaseAds>();}
    void Awake()
    {
        Instance=this;DontDestroyOnLoad(gameObject);nextInterstitial=Time.realtimeSinceStartupAsDouble+Math.Max(180,ReleaseSettings.Current.minimumInterstitialSeconds);
        SceneManager.sceneLoaded+=Loaded;
        #if UNITY_EDITOR
        if(UnityEditor.SessionState.GetBool("MountainAdventure.A14.SkipEditorAds",false))return;
        #endif
        MobileAds.RaiseAdEventsOnUnityMainThread=true;
        MobileAds.Initialize(_=>{initialised=true;LoadFullscreen();UpdateBanner();});
    }
    void Loaded(Scene scene,LoadSceneMode mode){UpdateBanner();}
    void UpdateBanner()
    {
        if(!initialised)return;
        bool menu=SceneManager.GetActiveScene().name==GameData.Current.menuScene;
        if(menu && banner==null){banner=new BannerView(BannerId,AdSize.Banner,AdPosition.Bottom);banner.LoadAd(new AdRequest());}
        if(banner!=null){if(menu && !busy)banner.Show();else banner.Hide();}
    }
    void LoadFullscreen()
    {
        retryAt=Time.unscaledTime+60;
        if(interstitial==null && !loadingInterstitial){loadingInterstitial=true;InterstitialAd.Load(InterstitialId,new AdRequest(),(ad,error)=>{
            loadingInterstitial=false;
            if(error!=null){Status="Ad unavailable";return;}interstitial=ad;
            ad.OnAdFullScreenContentClosed+=()=>{End();ad.Destroy();interstitial=null;};
            ad.OnAdFullScreenContentFailed+=_=>{End();ad.Destroy();interstitial=null;};
        });}
        if(rewarded==null && !loadingRewarded){loadingRewarded=true;RewardedAd.Load(RewardedId,new AdRequest(),(ad,error)=>{
            loadingRewarded=false;
            if(error!=null){Status="Ad unavailable";return;}rewarded=ad;Status="Reward ready";
            ad.OnAdFullScreenContentClosed+=()=>{End();ad.Destroy();rewarded=null;Status="Ads loading";};
            ad.OnAdFullScreenContentFailed+=_=>{End();ad.Destroy();rewarded=null;Status="Ad unavailable";};
        });}
    }
    void Update(){if(initialised && !busy && Time.unscaledTime>=retryAt)LoadFullscreen();}
    void Begin(Action done)
    {
        busy=true;afterAd=done;previousScale=Time.timeScale;previousAudioPause=AudioListener.pause;
        JuiceEffects.SetPaused(true);Time.timeScale=0;AudioListener.pause=true;if(banner!=null)banner.Hide();
    }
    void End()
    {
        if(!busy)return;busy=false;Time.timeScale=previousScale;AudioListener.pause=previousAudioPause;
        JuiceEffects.SetPaused(previousScale==0);var done=afterAd;afterAd=null;UpdateBanner();done?.Invoke();retryAt=Time.unscaledTime+1;
    }
    public void BetweenLevels(Action continueGame)
    {
        if(busy || Time.realtimeSinceStartupAsDouble<nextInterstitial || interstitial==null || !interstitial.CanShowAd()){continueGame();return;}
        Begin(continueGame);nextInterstitial=Time.realtimeSinceStartupAsDouble+Math.Max(180,ReleaseSettings.Current.minimumInterstitialSeconds);interstitial.Show();
    }
    public void WatchReward()
    {
        var session=GameSession.Instance;
        if(busy || !RewardReady || session==null || session.Level==null || !session.Playing)return;
        var level=session.Level;var ticket=new RewardTicket();
        Begin(null);
        rewarded.Show(_=>{
            if(session.Level!=level || !session.Playing)return;
            ticket.Grant(()=>{RewardsGranted++;session.AddRewardTime(ReleaseSettings.Current.rewardedSeconds);Status="Reward granted";});
        });
    }
    void OnDestroy()
    {
        SceneManager.sceneLoaded-=Loaded;if(busy)End();banner?.Destroy();interstitial?.Destroy();rewarded?.Destroy();if(Instance==this)Instance=null;
    }
}
