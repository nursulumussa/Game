using UnityEngine;
using UnityEngine.UI;

// Draws the real win ParticleSystem above the original opaque victory UI.
public class JuiceWinParticles : MaskableGraphic
{
    readonly ParticleSystem.Particle[] particles=new ParticleSystem.Particle[40];
    ParticleSystem source;
    Camera gameCamera;
    bool hadParticles;
    public void Bind(ParticleSystem system,Camera camera){source=system;gameCamera=camera;raycastTarget=false;SetVerticesDirty();}
    void Update()
    {
        bool alive=source!=null && source.IsAlive();
        if(alive || hadParticles)SetVerticesDirty();hadParticles=alive;
    }
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();if(source==null || gameCamera==null || !JuiceEffects.Active)return;
        int count=source.GetParticles(particles);var rect=rectTransform.rect;
        for(int i=0;i<count;i++)
        {
            var p=particles[i];Vector3 point=gameCamera.WorldToViewportPoint(p.position);if(point.z<=0)continue;
            Vector2 center=new Vector2((point.x-.5f)*rect.width,(point.y-.5f)*rect.height);
            float half=p.GetCurrentSize(source)*rect.height/(gameCamera.orthographicSize*4);
            Color32 color=p.GetCurrentColor(source);int first=mesh.currentVertCount;
            mesh.AddVert(center+new Vector2(-half,-half),color,new Vector2(0,0));
            mesh.AddVert(center+new Vector2(-half,half),color,new Vector2(0,1));
            mesh.AddVert(center+new Vector2(half,half),color,new Vector2(1,1));
            mesh.AddVert(center+new Vector2(half,-half),color,new Vector2(1,0));
            mesh.AddTriangle(first,first+1,first+2);mesh.AddTriangle(first,first+2,first+3);
        }
    }
}
