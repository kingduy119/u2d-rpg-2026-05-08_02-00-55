using UnityEngine;

public class GamePlayIdleState : GameplayState
{
    TargetController _target;

    public GamePlayIdleState(GamePlayController controller) : base(controller) { }

    public override void Enter()
    {
        Controller.OnChange?.Invoke();
        Controller.OnIdleStateEnter?.Invoke();

        Controller.FillResource();

    }

    public override void Execute()
    {
        if (Input.MouseOver) return;
        if (Input.IsMouseDown) OnPointerDown();
        else if (Input.IsMouseUp) OnPointerUp();

        HandleTarget();
    }
    private void OnPointerDown()
    {
        if (_target == null)
        {
            Collider2D collider = Input.PointerCollider2D("Player");
            if (collider != null)
            {
                _target = collider.GetComponent<TargetController>();
            }
        }
    }

    private void OnPointerUp()
    {
        if (_target == null) return;
        Controller.OnChangeTargetPosition?.Invoke(_target);
        _target = null;
    }

    private void HandleTarget()
    {
        if (_target == null) return;

        _target.MoveByPointer(Input.MouseWorldPosition);
        Controller.OnMoveTarget?.Invoke(_target.GetPosition());
    }
}

