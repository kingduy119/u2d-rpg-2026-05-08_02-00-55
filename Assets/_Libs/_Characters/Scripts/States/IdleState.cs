
namespace Characters
{
    public class IdleState : CharacterState
    {
        public IdleState(Character character) : base(character) { }
        public override void Execute()
        {
            if (_Character.nextState is not IdleState)
                _Character.States.TransitionTo(_Character.nextState);
        }
    }
}