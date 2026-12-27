using UnityEngine;
using Weapons;

namespace Characters
{
    public class ArcherCombatState : CharacterCombatState
    {
        public ProjectilePool ProjectilePool;

        public override void Enter()
        {
            base.Enter();
            FlipToShoot();
        }

        public void Shoot()
        {
            if (ProjectilePool) ProjectilePool.Shoot(_Character.AttackPoint, _Character.Target);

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