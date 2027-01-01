

using UnityEngine;

namespace Characters
{
    public class HealthBarView : MonoBehaviour, IDamageable
    {
        [SerializeField] private Transform _healthBar;

        bool _isDirty;
        private float _health = 10f;
        public float Health
        {
            get => _health; set
            {
                _health = value;
                _isDirty = true;
            }
        }
        public float MaxHealth = 10f;
        public float Percent => Health / MaxHealth;

        private void Awake()
        {
            if (_healthBar != null)
                UpdateUI();
        }

        void Update()
        {
            if (_isDirty)
            {
                _isDirty = false;
                UpdateUI();
            }
        }

        public void Init(HealthData healthData)
        {
            Health = healthData.Health;
            MaxHealth = healthData.MaxHealth;
            UpdateUI();
        }

        public void TakeDamage(float amount)
        {
            if (Health > 0)
            {
                Health -= amount;
                UpdateUI();
                return;
            }

            if (TryGetComponent<Character>(out var character))
            {
                character.Dead();
            }
        }

        private void UpdateUI()
        {
            Vector3 scale = _healthBar.localScale;
            scale.x = Percent;
            _healthBar.localScale = scale;
        }
    }
}