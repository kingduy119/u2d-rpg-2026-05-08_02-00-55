using VContainer;
using VContainer.Unity;
using UnityEngine;
using Characters;
using System;
using Weapons;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using AdsLib;

public class GamePlayProperties
{
    [Inject] readonly public FactoryService Factory;
    [Inject] readonly public ProfileSerice ProfileSerice;
    [Inject] readonly public InputService Input;
    [Inject] readonly public LevelService LevelService;

    [Inject] readonly public GamePlayResourceView ResourceView;

    [Inject] readonly protected AdsManager _AdsManager;

    public Dictionary<Vector3Int, TargetController> EnemyObjects = new();
    public Dictionary<Vector3Int, TargetController> PlayerObjects = new();
    public List<TargetController> Enemies => EnemyObjects.Values
        .Where(v => v != null)
        .ToList();
    public List<TargetController> Players => PlayerObjects.Values
        .Where(v => v != null)
        .ToList();

    public readonly StateMachine States = new();
    public IState IdleState;
    public IState StartState;

    public List<GameObject> PlayerHealths;

    public Action OnChange;
    public Action OnIdleStateEnter;
    public Action OnPlayStateEnter;
    public Action<string> OnNoticeMatch;
    public Action<Vector3> OnMoveTarget;
    public Action<TargetController> OnChangeTargetPosition;

    protected int _gameSpeed = 1;
    protected bool _isDirty = false;
    public int GameSpeed
    {
        get => _gameSpeed;
        set
        {
            _gameSpeed = value;
            _gameSpeed = _gameSpeed % 2 + 1;
            Time.timeScale = _gameSpeed;
            _isDirty = true;
        }
    }

}

public class GamePlayController : GamePlayProperties, IStartable, IDisposable, ITickable
{

    public void Start()
    {
        IdleState = new GamePlayIdleState(this);
        StartState = new GamePlayStartState(this);
        States.Initialize(IdleState);

        CterEvent.Shoot += Character_Shoot;
    }


    public void Tick()
    {
        States.Execute();

        if (_isDirty)
        {
            _isDirty = false;
            OnChange?.Invoke();
        }
    }

    public void Dispose()
    {
        GameSpeed = 1;

        ProfileSerice.gResources.Reset();

        CterEvent.Shoot -= Character_Shoot;

        Factory.ClearPool();
    }

    public void GameSpeedUp() => GameSpeed++;

    public void StartWave()
    {
        if (States.CurrentState is not GamePlayStartState)
            States.TransitionTo(StartState);
    }

    public void HandleConfirmClick()
    {
        if (LevelService.LevelSelected.NextWave())
        {
            if (States.CurrentState is not GamePlayIdleState)
                States.TransitionTo(IdleState);
        }
        else
        {
            LevelService.UnlockNextLevel();

            var reward = LevelService.LevelSelected.Reward;
            ProfileSerice.ClaimRewards(reward);

            _AdsManager.ShowAds = true;
            SceneEvents.ChangeScene?.Invoke(SceneEvents.GAME_MENU);
        }
    }

    public void FillResource()
    {
        var resource = LevelService.LevelSelected.CurrentWave.Reward;
        ProfileSerice.gResources.Add(resource);
    }

    private void Character_Shoot(Character cter, ProjectSO projectSO)
    {
        Vector2 direction = (cter.Target.position - cter.transform.position).normalized;
        var projectile = Factory.GetPrefab(projectSO);

        if (projectile != null)
        {
            projectile.Target = cter.Target.gameObject;
            projectile.Launch(cter.AttackPoint.transform, direction);
        }
    }
}

