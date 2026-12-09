
using UnityEngine;

public class Target : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.StartsWith("Bullet"))
        {
            JuiceEffects.Hit(gameObject);
            JuiceEffects.Emit(JuiceEvent.Death,JuiceEffects.Center(gameObject));
            ProjectilePool.Despawn(other.gameObject);
            Destroy(gameObject);
        }
    }
}
