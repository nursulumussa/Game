using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance {get;private set;}
    readonly Dictionary<GameObject,ObjectPool<PooledProjectile>> pools=new Dictionary<GameObject,ObjectPool<PooledProjectile>>();
    public static bool PoolingEnabled=true;
    public int Created {get;private set;}
    public int Reused {get;private set;}
    void Awake(){Instance=this;DontDestroyOnLoad(gameObject);UnityEngine.SceneManagement.SceneManager.sceneLoaded+=ClearActive;}
    void ClearActive(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var item in GetComponentsInChildren<PooledProjectile>())item.Release();}
    public static GameObject Spawn(GameObject prefab,Vector3 position,Quaternion rotation,float lifetime)
    {
        if(!PoolingEnabled || !ReleaseSettings.Current.projectilePoolingEnabled){var raw=Instantiate(prefab,position,rotation);Destroy(raw,lifetime);return raw;}
        if(Instance==null)new GameObject("Projectile pools").AddComponent<ProjectilePool>();
        var manager=Instance;
        if(!manager.pools.TryGetValue(prefab,out var pool))
        {
            ObjectPool<PooledProjectile> owner=null;
            owner=new ObjectPool<PooledProjectile>(()=>{
                var item=Instantiate(prefab,manager.transform).AddComponent<PooledProjectile>();
                item.Owner=owner;manager.Created++;return item;
            },null,item=>item.gameObject.SetActive(false),item=>{if(item!=null)Destroy(item.gameObject);},true,16,ReleaseSettings.Current.maximumPooledProjectiles);
            pool=owner;manager.pools.Add(prefab,pool);
        }
        int created=manager.Created;var result=pool.Get();if(created==manager.Created)manager.Reused++;
        result.transform.SetPositionAndRotation(position,rotation);result.gameObject.SetActive(true);result.Begin(lifetime);return result.gameObject;
    }
    public static void Despawn(GameObject target)
    {
        var item=target.GetComponent<PooledProjectile>();if(item!=null)item.Release();else Destroy(target);
    }
    void OnDestroy(){UnityEngine.SceneManagement.SceneManager.sceneLoaded-=ClearActive;if(Instance==this)Instance=null;}
}
public class PooledProjectile : MonoBehaviour
{
    public IObjectPool<PooledProjectile> Owner;
    bool released;float expires;Collider2D[] colliders;
    public void Begin(float lifetime)
    {
        released=false;expires=Time.time+lifetime;
        if(colliders==null)colliders=GetComponentsInChildren<Collider2D>();
        foreach(var collider in colliders)collider.enabled=true;
    }
    void Update(){if(!released && Time.time>=expires)Release();}
    public void Release(){if(released)return;released=true;Owner.Release(this);}
}
