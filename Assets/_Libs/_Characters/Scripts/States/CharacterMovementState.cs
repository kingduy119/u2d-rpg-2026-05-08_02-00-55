using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using Weapons;

namespace Characters
{
    public class CharacterMovementState : CharacterStateView
    {
        private static readonly int RunSpeedHash = Animator.StringToHash("RunSpeed");
        protected MoveData Data;
        public override void Init(Character character)
        {
            base.Init(character);
            Data = _Character.SO.Move;
        }

        public override void Execute()
        {
            HandleMovement(_Character.Direction);

            if (_Character.nextState is ICterCombat)
                _Character.States.TransitionTo(_Character.CombatState);
        }

        public override void Exit()
        {
            _Character.Rb.linearVelocity = Vector2.zero;
            _Character.Anim.SetFloat(RunSpeedHash, _Character.Rb.linearVelocity.magnitude);
        }

        private void HandleMovement(Vector2 input)
        {
            Vector2 direction = input.normalized;
            _Character.Rb.linearVelocity = direction * Data.Speed;
            _Character.Anim.SetFloat(RunSpeedHash, _Character.Rb.linearVelocity.magnitude);

            if (direction.x > 0 && _Character.transform.localScale.x < 0 ||
                direction.x < 0 && _Character.transform.localScale.x > 0)
            {
                _Character.Flip();
            }
        }
    }

}