
using UnityEngine;
using UnityEngine.Pool;

namespace Weapons
{
    public class Projectile : MonoBehaviour
    , IPoolable<Projectile>
    {
        public IObjectPool<Projectile> Pool { get; set; }
        public ProjectSO SO;
        ProjectileData Data;
        Vector3 Direction = Vector3.right;
        float _lifeTime = 9f;
        bool _isRelease = false;

        public GameObject Target;

        void Awake()
        {

            if (SO == null) return;

            Data = new(SO.Data);
            _lifeTime = Data.LifeTime;
            RotateArrow();
        }

        void OnEnable()
        {
            _lifeTime = Data.LifeTime;
            _isRelease = false;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        }

        public void Launch(Transform parent, Transform target)
        {
            if (target == null) return;

            Target = target.gameObject;

            Collider2D col = target.GetComponent<Collider2D>();
            Vector3 aimPoint = col != null ? col.bounds.center : target.position;

            Direction = (aimPoint - parent.transform.position).normalized;
            transform.position = parent.position;

            RotateArrow();
        }

        protected virtual void Update()
        {
            if (_lifeTime <= 0)
            {
                Deactivate();
                return;
            }
            _lifeTime -= Time.deltaTime;
            transform.position += Data.Speed * Time.deltaTime * Direction;
        }

        private void RotateArrow()
        {
            float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + 180f));
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag(Target.tag)) return;

            DamageableHelper.CheckCollisionInterfaces(collision.gameObject, Data.Damage);
            Deactivate();
        }

        public virtual void Deactivate()
        {
            if (_isRelease) return;

            _isRelease = true;
            if (Pool == null) Destroy(gameObject);
            else Pool?.Release(this);
        }
    }

}
