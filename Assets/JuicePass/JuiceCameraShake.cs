using UnityEngine;

[DefaultExecutionOrder(10000)]
public class JuiceCameraShake : MonoBehaviour
{
    Vector3 offset;
    double until;
    float amplitude;
    void Update(){transform.localPosition-=offset;offset=Vector3.zero;}
    public void Trigger(float seconds,float distance){until=Time.realtimeSinceStartupAsDouble+seconds;amplitude=distance;}
    void LateUpdate()
    {
        if(!JuiceEffects.Active || JuiceEffects.IsPaused)return;
        float remaining=(float)(until-Time.realtimeSinceStartupAsDouble);
        if(remaining<=0)return;
        float t=Time.unscaledTime*91;
        offset=new Vector3(Mathf.Sin(t),Mathf.Sin(t*1.37f+2),0)*amplitude*Mathf.Clamp01(remaining/JuiceEffects.Instance.Config.shakeSeconds);
        transform.localPosition+=offset;
    }
    public void ResetShake(){transform.localPosition-=offset;offset=Vector3.zero;until=0;}
    void OnDisable(){ResetShake();}
}
