using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using Weapons;

namespace Characters
{
    public class ArcherCombatState : CombatState
    {
        private ProjectSO _projectSO;

        public ArcherCombatState(Character character, ProjectSO projectSO = null) : base(character)
        {
            _projectSO = projectSO;
        }

        protected override async UniTask Attack()
        {
            if (!AttackActive) return;

            if (_Character == null || _Character.Anim == null)
                return;

            FlipToShoot();
            _attacking = true;
            _Character.Anim.SetBool(IsAttacking1Hash, true);

            await UniTask.Delay(200);
            CterEvent.Shoot?.Invoke(_Character, _projectSO);
            // await UniTask.Delay(100);

            if (_Character == null || _Character.Anim == null)
                return;

            _Character.Anim.SetBool(IsAttacking1Hash, false);

            await UniTask.Delay(200);
            _attacking = false;
            _attackCooldown = _combatData.AttackSpeed;
        }

        private void FlipToShoot()
        {
            if (_Character.Target == null) return;

            Vector2 direction = (_Character.Target.position - _Character.transform.position).normalized;
            if (direction.x > 0 && _Character.transform.localScale.x < 0 ||
                direction.x < 0 && _Character.transform.localScale.x > 0)
            {
                _Character.Flip();
            }
        }
    }

}