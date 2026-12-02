using UnityEngine;
using UnityEngine.Rendering;

public enum JuiceEvent { Hit, Pickup, Death, Landing, Win, Jump, Shot }

[CreateAssetMenu(menuName="Mountain Adventure/Juice Settings")]
public class JuiceSettings : ScriptableObject
{
    public Material flashMaterial, particleMaterial;
    public VolumeProfile volumeProfile;
    public int poolSize=12, maxParticlesPerBurst=40;
    public float flashSeconds=0.12f, hitStopSeconds=0.05f;
    public float shakeSeconds=0.13f, shakeDistance=0.075f;
    public float deathTransitionSeconds=0.22f;
    public Color hitColor=new Color(1,0.63f,0.15f), pickupColor=new Color(1,0.85f,0.12f);
    public Color deathColor=new Color(1,0.32f,0.15f), dustColor=new Color(0.75f,0.62f,0.4f,0.6f);
}
