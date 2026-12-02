using UnityEngine;

public class JuiceActor : MonoBehaviour
{
    JuiceFlash[] flashes;
    void Awake(){Cache();}
    public void Cache(){flashes=GetComponentsInChildren<JuiceFlash>(true);}
    public void Flash(){foreach(var flash in flashes)if(flash!=null)flash.Trigger();}
}
