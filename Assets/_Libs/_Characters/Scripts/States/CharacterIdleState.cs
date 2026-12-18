
namespace Characters
{
    public interface ICterIdleState { }
    public class CharacterIdleState : CharacterStateView, ICterIdleState
    {
        // public IdleState(Character character) : base(character) { }
        public override void Execute()
        {
            if (_Character.nextState is not ICterIdleState)
                _Character.States.TransitionTo(_Character.nextState);
        }
    }
}