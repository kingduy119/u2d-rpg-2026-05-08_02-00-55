using UnityEngine;
using UnityEngine.Pool;
using Weapons;

public class ProjectilePool : MonoBehaviour
{
    private IObjectPool<Projectile> _pool;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private bool collectionCheck = true;
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    public IObjectPool<Projectile> ObjectPool => _pool;

    void Awake()
    {
        _pool = new ObjectPool<Projectile>(CreateProjectile,
                OnGetFromPool, OnReleaseToPool, OnDestroyPooledObject,
                collectionCheck, defaultCapacity, maxSize);
    }

    public void Shoot(Transform transform, Transform target)
    {
        var projectile = _pool.Get();
        if (projectile == null) return;

        projectile.Launch(transform, target);
    }

    private Projectile CreateProjectile()
    {
        Projectile projectileInstance = Instantiate(projectilePrefab, transform);
        projectileInstance.Pool = _pool;
        return projectileInstance;
    }
    private void OnGetFromPool(Projectile pooledObject)
    {
        pooledObject.gameObject.SetActive(true);
    }

    private void OnReleaseToPool(Projectile pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
    }

    private void OnDestroyPooledObject(Projectile pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }
}