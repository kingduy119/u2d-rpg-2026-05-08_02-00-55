

using UnityEngine;
using Weapons;

namespace Characters
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CharacterIdleState))]
    [RequireComponent(typeof(CharacterMovementState))]
    [RequireComponent(typeof(CharacterCombatState))]
    // [RequireComponent(typeof(CharacterCombat))]
    public abstract class CharacterAbstract : MonoBehaviour,
            ICterAbstract
    {
        public CharacterSO DefaultSO;

        public Animator Anim { get; protected set; }
        public Rigidbody2D Rb { get; protected set; }

        public CharacterSO SO { get; set; }

        public CharacterIdleState idleState;
        public CharacterMovementState movementState;
        public CharacterCombatState combatState;

        protected bool _isRelease = false;

        protected void OnValidate()
        {
            SO = DefaultSO;
        }

        protected void OnEnable()
        {
            _isRelease = false;
        }

        protected virtual void Awake()
        {
            Anim = GetComponent<Animator>();
            Rb = GetComponent<Rigidbody2D>();
            SO = DefaultSO;

            idleState = GetComponent<CharacterIdleState>();
            movementState = GetComponent<CharacterMovementState>();
            combatState = GetComponent<CharacterCombatState>();
        }

        protected virtual void Update()
        {
            combatState.RunCoolDown();
        }

        public void Flip()
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}