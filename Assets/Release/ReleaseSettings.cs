using UnityEngine;

[CreateAssetMenu(menuName="Mountain Adventure/Release Settings")]
public class ReleaseSettings : ScriptableObject
{
    public float rewardedSeconds=30;
    public float minimumInterstitialSeconds=180;
    public int maximumPooledProjectiles=64;
    public bool projectilePoolingEnabled=true;
    public static ReleaseSettings Current=>Resources.Load<ReleaseSettings>("Release/ReleaseSettings");
}
