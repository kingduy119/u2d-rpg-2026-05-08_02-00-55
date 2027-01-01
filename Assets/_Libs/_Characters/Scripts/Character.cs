using UnityEngine;
using UnityEngine.Pool;

namespace Characters
{
    public class CharacterHealth : CharacterAbstract, IDamageable
    {
        [Header("Character Health")]
        [SerializeField] private Transform _healthBar;

        float _health = 10;
        public float Health
        {
            get => _health;
            set
            {
                _health = value;
                _isDirty = true;
            }
        }

        float _maxhealth = 10;
        public float MaxHealth
        {
            get => _maxhealth;
            set
            {
                _maxhealth = value;
                _isDirty = true;
            }
        }
        HealthData _healtData;
        public HealthData HealthData
        {
            get => _healtData;
            set
            {
                _healtData = value;
                MaxHealth = _healtData.MaxHealth;
                Health = MaxHealth;
            }
        }


        public void TakeDamage(float amount)
        {
            Health += amount;
            if (Health <= 0)
            {
                Dead();
            }
        }

        public void UpdateView()
        {
            Vector3 scale = _healthBar.localScale;
            scale.x = _health / _maxhealth;//Percent;
            _healthBar.localScale = scale;
        }

    }

    public class Character : CharacterHealth, ICter, IPoolable<Character>
    {
        public IObjectPool<Character> Pool { get; set; }
        public LayerMask TargetLayer { get; private set; }
        public void SetTargetLayer(LayerMask layer) => TargetLayer = layer;

        public Vector2 Direction { get; private set; }
        public Transform AttackPoint { get; private set; }
        public Transform Target { get; set; }

        public StateMachine States = new();
        public IState nextState;
        public IState IdleState;
        public IState MovementState;
        public IState CombatState;

        protected override void Awake()
        {
            base.Awake();
            AttackPoint = transform.Find("attack_point");
        }

        protected virtual void Start()
        {
            InitStates();

            States.Initialize(IdleState);
            nextState = IdleState;
        }

        protected virtual void InitStates()
        {
            idleState.Init(this);
            movementState.Init(this);
            combatState.Init(this);

            IdleState = idleState;
            MovementState = movementState;
            CombatState = combatState;
        }

        // protected override void OnEnable()
        // {
        //     base.OnEnable();
        //     States.Initialize(IdleState);
        //     nextState = IdleState;
        // }

        protected override void Update()
        {
            base.Update();
            if (_isDirty)
            {
                UpdateView();
                _isDirty = false;
            }
        }

        protected virtual void FixedUpdate()
        {
            States.Execute();
        }

        public void Idle()
        {
            nextState = IdleState;
            Direction = Vector2.zero;
        }

        public void Move(Vector2 input)
        {
            if (States.CurrentState is CombatState || nextState is CombatState) return;

            Direction = input;
            if (Direction == Vector2.zero)
                nextState = IdleState;
            else
                nextState = MovementState;
        }

        public void Attack(Transform target)
        {
            Target = target;
            if (States.CurrentState is not ICterCombat)
                nextState = CombatState;
        }

        public override void Dead()
        {
            Deactive();
            CterEvent.Dead?.Invoke(gameObject);
        }

        public void Deactive()
        {
            if (_isRelease) return;

            _isRelease = true;
            Target = null;

            if (Pool == null) Destroy(gameObject);
            else Pool?.Release(this);
        }
    }

}
