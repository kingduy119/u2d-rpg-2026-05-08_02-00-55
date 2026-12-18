using UnityEngine;
using Weapons;

namespace Characters
{
    public class ArcherCombatState : CharacterCombatState
    {
        public ProjectSO ProjectDto;

        public void Init(Character character, ProjectSO projectDto)
        {
            Init(character);
            ProjectDto = projectDto;
        }

        public override void Enter()
        {
            base.Enter();
            FlipToShoot();
        }

        public void Shoot()
        {
            CterEvent.Shoot?.Invoke(_Character, ProjectDto);
            _Character.Anim.SetBool(IsAttacking1Hash, false);
            _attackCooldown = _combatData.AttackSpeed;
            _attacking = false;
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