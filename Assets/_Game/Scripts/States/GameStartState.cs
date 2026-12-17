using Characters;
using UnityEngine;

public class GamePlayStartState : GameplayState
{


    bool _stoped;

    public GamePlayStartState(GamePlayController controller) : base(controller) { }

    public override void Enter()
    {
        Controller.OnChange?.Invoke();
        Controller.OnPlayStateEnter?.Invoke();

        CterEvent.Dead += CterDead;
        _stoped = false;
    }


    public override void Exit()
    {
        CterEvent.Dead -= CterDead;
    }

    private void CterDead(GameObject obj)
    {
        if (_stoped) return;

        if (obj.TryGetComponent<TargetController>(out var control))
        {
            if (obj.CompareTag("Enemy"))
            {
                Controller.EnemyObjects.Remove(control.Cell);
                foreach (var target in Controller.Players)
                    target.SetTargets(Controller.Enemies);

                if (Controller.Enemies.Count <= 0)
                {
                    Controller.OnNoticeMatch?.Invoke("Winner");
                    _stoped = true;
                }
            }
            else if (obj.CompareTag("Player"))
            {
                Controller.PlayerObjects.Remove(control.Cell);
                foreach (var target in Controller.Enemies)
                {
                    target.SetTargets(Controller.Players);
                }

                if (Controller.Players.Count <= 0)
                {
                    PlayerTakeHealth(-1);
                    Controller.OnNoticeMatch?.Invoke(Controller.PlayerHealth <= 0 ? "Gameover" : "Lose");
                    _stoped = true;
                }
            }
        }
    }

    void PlayerTakeHealth(int health)
    {
        Controller.PlayerHealth += health;
    }
}
