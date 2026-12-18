using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using Weapons;

namespace Characters
{
    public interface ICterCombat
    {
    }

    public class CharacterCombatState : MonoBehaviour, IState, ICterCombat
    {
        protected static readonly int IsAttacking1Hash = Animator.StringToHash("isAttacking1");
        protected Character _Character;
        protected CombatData _combatData;
        protected bool _attacking;
        protected float _attackCooldown = 0f;
        protected bool CanAttack => _attackCooldown <= 0 && !_attacking;


        public void Init(Character character)
        {
            _Character = character;
            _combatData = character.SO.Combat;
        }

        public virtual void Enter()
        {
            if (!CanAttack) return;

            _attacking = true;
            _Character.Anim.SetBool(IsAttacking1Hash, true);
        }

        // void Update()
        // {
        //     if (_attackCooldown > 0) _attackCooldown -= Time.deltaTime;
        // }

        public void Execute()
        {
            if (CanAttack)
            {
                _Character.nextState = _Character.IdleState;
                _Character.States.TransitionTo(_Character.nextState);
            }
        }
        public void Exit() { }

        public void RunCoolDown()
        {
            if (_attackCooldown > 0) _attackCooldown -= Time.deltaTime;
        }

        public void CheckAttackCollision2D()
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

            _attacking = false;
            _Character.Anim.SetBool(IsAttacking1Hash, false);
            _attackCooldown = _combatData.AttackSpeed;
        }
    }
}