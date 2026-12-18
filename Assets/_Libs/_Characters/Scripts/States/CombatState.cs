using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using Weapons;

namespace Characters
{

    public class CombatState : CharacterState//, ICterState
    {
        protected static readonly int IsAttacking1Hash = Animator.StringToHash("isAttacking1");
        protected CombatData _combatData;
        protected bool _attacking;
        protected float _attackCooldown = 0f;
        protected bool AttackActive => _attackCooldown <= 0 && !_attacking;


        public CombatState(Character character) : base(character)
        {
            _combatData = character.SO.Combat;
        }

        public override void Enter()
        {
            Attack().Forget();
        }

        public override void Execute()
        {
            if (AttackActive)
            {
                _Character.nextState = _Character.IdleState;
                _Character.States.TransitionTo(_Character.nextState);
            }
        }

        // public virtual void Tick(float deltaTime)
        // {
        //     if (_attackCooldown > 0) _attackCooldown -= deltaTime;
        // }

        protected virtual async UniTask Attack()
        {
            if (!AttackActive) return;

            if (_Character == null || _Character.Anim == null)
                return;


            _attacking = true;
            _Character.Anim.SetBool(IsAttacking1Hash, true);

            await UniTask.Delay(200);
            CheckAttackCollision2D();

            if (_Character == null || _Character.Anim == null)
                return;

            _Character.Anim.SetBool(IsAttacking1Hash, false);

            _attacking = false;
            _attackCooldown = _combatData.AttackSpeed;
        }

        private void CheckAttackCollision2D()
        {
            Collider2D[] targets = Physics2D.OverlapCircleAll(
                _Character.AttackPoint.position,
                _combatData.AttackRange,
                _Character.TargetLayer
            );

            if (targets.Length > 0)
            {
                DamageableHelper.CheckCollisionInterfaces(targets[0].gameObject, _combatData.AttackDamage);
            }
        }
    }
}