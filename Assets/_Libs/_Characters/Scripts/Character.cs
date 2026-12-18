using UnityEngine;
using UnityEngine.Pool;

namespace Characters
{
    public class Character : CharacterAbstract, ICter, IPoolable<Character>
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

        public void Dead()
        {
            Deactive();
            CterEvent.Dead?.Invoke(gameObject);
        }
        public void Deactive()
        {
            if (Pool != null)
            {
                if (gameObject.activeInHierarchy)
                    Pool.Release(this);
            }
            else
                Destroy(gameObject);
        }
    }

}
