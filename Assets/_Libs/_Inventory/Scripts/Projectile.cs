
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

        public GameObject Target;

        void Awake()
        {

            if (SO == null) return;

            Data = new(SO.Data);
            _lifeTime = Data.LifeTime;
            RotateArrow();
        }

        public void Launch(Transform parent, Vector2 direction)
        {
            Direction = direction;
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
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag(Target.tag)) return;

            DamageableHelper.CheckCollisionInterfaces(collision.gameObject, Data.Damage);
            Deactivate();
        }

        public virtual void Deactivate()
        {
            if (Pool == null) Destroy(gameObject);
            else Pool?.Release(this);
        }
    }

}
