using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using Weapons;

namespace Characters
{
    public static class CterEvent
    {
        public static Action<Character, ProjectSO> Shoot;
        public static Action<GameObject> Dead;
    }

    public abstract class CharacterState : IState
    {
        protected readonly Character _Character;
        public CharacterState(Character character)
        {
            _Character = character;
        }

        public virtual void Execute() { }
        public virtual void Enter() { }
        public virtual void Exit() { }
    }

    public abstract class CharacterStateView : MonoBehaviour, IState
    {
        protected Character _Character;
        public virtual void Init(Character character)
        {
            _Character = character;
        }

        public virtual void Execute() { }
        public virtual void Enter() { }
        public virtual void Exit() { }
    }
}