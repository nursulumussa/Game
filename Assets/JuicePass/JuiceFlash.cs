using UnityEngine;

public class JuiceFlash : MonoBehaviour
{
    static readonly int FlashId=Shader.PropertyToID("_FlashAmount");
    SpriteRenderer sprite;
    Material original;
    MaterialPropertyBlock block;
    float remaining;
    void Awake(){sprite=GetComponent<SpriteRenderer>();original=sprite.sharedMaterial;block=new MaterialPropertyBlock();}
    public void Configure(bool enabled)
    {
        if(sprite==null)return;
        sprite.sharedMaterial=enabled?JuiceEffects.Instance.Config.flashMaterial:original;
        if(!enabled){remaining=0;Apply(0);}
    }
    public void Trigger(){remaining=JuiceEffects.Instance.Config.flashSeconds;Apply(1);}
    void Update()
    {
        if(remaining<=0 || JuiceEffects.IsPaused)return;
        remaining=Mathf.Max(0,remaining-Time.unscaledDeltaTime);
        Apply(remaining/Mathf.Max(0.001f,JuiceEffects.Instance.Config.flashSeconds));
    }
    void Apply(float amount){if(sprite==null)return;sprite.GetPropertyBlock(block);block.SetFloat(FlashId,amount);sprite.SetPropertyBlock(block);}
    void OnDisable(){remaining=0;if(sprite!=null){sprite.sharedMaterial=original;Apply(0);}}
}
