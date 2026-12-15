using Characters;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class GamePlayStartState : GameplayState
{
    // List<TargetController> Enemies => Controller.EnemyObjects.Values
    //     .Where(v => v != null)
    //     .ToList();
    // List<TargetController> Players => Controller.PlayerObjects.Values
    //     .Where(v => v != null)
    //     .ToList();

    bool _stoped;

    public GamePlayStartState(GamePlayController controller) : base(controller) { }

    public override void Enter()
    {
        Controller.OnChange?.Invoke();
        Controller.OnPlayStateEnter?.Invoke();

        // CterEvent.Dead += CterDead;

        // foreach (var target in Enemies.Concat(Players))
        // {
        //     if (target.gameObject.CompareTag("Enemy"))
        //         target.SetTargets(Players);
        //     else if (target.gameObject.CompareTag("Player"))
        //         target.SetTargets(Enemies);

        //     target.enabled = true;
        // }

        // _stoped = false;
    }


    public override void Exit()
    {
        // CterEvent.Dead -= CterDead;
    }

    private void CterDead(GameObject obj)
    {
        if (_stoped) return;

        // var control = obj.GetComponent<TargetController>();
        if (obj.TryGetComponent<TargetController>(out var control))
        {
            if (obj.CompareTag("Enemy"))
            {
                // Controller.EnemyObjects.Remove(control.Cell);
                // foreach (var target in Players)
                //     target.SetTargets(Enemies);

                // if (Enemies.Count <= 0)
                // {
                //     Controller.OnNoticeMatch?.Invoke("Winner");
                //     _stoped = true;
                // }
            }
            else if (obj.CompareTag("Player"))
            {
                // Controller.PlayerObjects.Remove(control.Cell);
                // foreach (var target in Enemies)
                // {
                //     target.SetTargets(Players);
                // }

                // if (Players.Count <= 0)
                // {
                //     Controller.OnNoticeMatch?.Invoke("Lose");
                //     if (Controller.PlayerHealths.Count > 0)
                //     {
                //         var item = Controller.PlayerHealths[0];
                //         Controller.PlayerHealths.RemoveAt(0);
                //         item.SetActive(false);
                //     }
                //     _stoped = true;
                // }
            }
        }
    }
}
