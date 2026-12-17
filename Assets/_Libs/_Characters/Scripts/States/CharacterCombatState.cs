using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using Weapons;

namespace Characters
{

    public class CharacterCombatState : MonoBehaviour, IState
    {
        protected static readonly int IsAttacking1Hash = Animator.StringToHash("isAttacking1");
        protected Character _Character;
        protected CombatData _combatData;
        protected bool _attacking;
        protected float _attackCooldown = 0f;
        protected bool AttackActive => _attackCooldown <= 0 && !_attacking;

        // public CombatState(Character character) : base(character)
        // {
        //     _combatData = character.SO.Combat;
        // }
        public void Init(Character character)
        {
            _Character = character;
            _combatData = character.SO.Combat;
        }

        public void Enter()
        {
            //     Attack().Forget();
            Attack();
        }

        public void Execute()
        {
            if (AttackActive)
            {
                _Character.nextState = _Character.idleState;
                _Character.States.TransitionTo(_Character.nextState);
            }
        }
        public void Exit()
        {
            _Character.Anim.SetBool(IsAttacking1Hash, false);

            _attacking = false;
            _attackCooldown = _combatData.AttackSpeed;
        }

        // public virtual void Tick(float deltaTime)
        // {
        //     if (_attackCooldown > 0) _attackCooldown -= deltaTime;
        // }

        protected void Attack()
        {
            if (!AttackActive) return;

            if (_Character == null || _Character.Anim == null)
                return;

            _attacking = true;
            _Character.Anim.SetBool(IsAttacking1Hash, true);

            // await UniTask.Delay(200);
            // CheckAttackCollision2D();

            // if (_Character == null || _Character.Anim == null)
            //     return;

            // _Character.Anim.SetBool(IsAttacking1Hash, false);

            // _attacking = false;
            // _attackCooldown = _combatData.AttackSpeed;
        }
        // protected virtual async UniTask Attack()
        // {
        //     if (!AttackActive) return;

        //     if (_Character == null || _Character.Anim == null)
        //         return;


        //     _attacking = true;
        //     _Character.Anim.SetBool(IsAttacking1Hash, true);

        //     await UniTask.Delay(200);
        //     // CheckAttackCollision2D();

        //     if (_Character == null || _Character.Anim == null)
        //         return;

        //     _Character.Anim.SetBool(IsAttacking1Hash, false);

        //     _attacking = false;
        //     _attackCooldown = _combatData.AttackSpeed;
        // }

        // private void CheckAttackCollision2D()
        // {
        //     Collider2D[] targets = Physics2D.OverlapCircleAll(
        //         _Character.AttackPoint.position,
        //         _combatData.AttackRange,
        //         _Character.TargetLayer
        //     );

        //     if (targets.Length > 0)
        //     {
        //         DamageableHelper.CheckCollisionInterfaces(targets[0].gameObject, _combatData.AttackDamage);
        //     }
        // }
    }
}