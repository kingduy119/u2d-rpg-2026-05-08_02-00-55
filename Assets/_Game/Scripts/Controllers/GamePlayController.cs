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


    // [Inject] readonly public GamePlayTilemapView Tilemap;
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
    // public Dictionary<Vector3Int, CharacterSO> EnemyMapSO = new();
    // public Dictionary<Vector3Int, CharacterSO> PlayerMapSO = new();

    public readonly StateMachine States = new();
    public IState IdleState;
    public IState StartState;

    public List<GameObject> PlayerHealths;

    public Action<string> OnNoticeMatch;
    // public Action OnRefreshCards;
    public Action OnChange;
    public Action OnIdleStateEnter;
    public Action OnPlayStateEnter;
    // public Action<LevelDto.Wave> OnSpawnEnemies;

    protected int _gameSpeed = 1;
    protected bool _isDirty = false;
    public int GameSpeed
    {
        get => _gameSpeed;
        set
        {
            _gameSpeed = Mathf.Clamp(value, 1, 2);
            Time.timeScale = value;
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
        ButtonEvents.OnClick += ButtonEvents_OnClick;

    }

    public void GameSpeedUp() => GameSpeed++;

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
        ButtonEvents.OnClick -= ButtonEvents_OnClick;

        Factory.ClearPool();
    }

    private void ButtonEvents_OnClick(string eventName)
    {
        switch (eventName)
        {
            // case "Idle_Start":
            //     if (States.CurrentState is not GamePlayStartState)
            //         States.TransitionTo(StartState);
            //     break;
            case "Play_Confirm":
                HandleConfirmClick();
                break;
            // case "GL_ResetCards":
            //     HandleResetCards();
            // break;
            default:
                break;
        }
    }
    public void StartWave()
    {
        if (States.CurrentState is not GamePlayStartState)
            States.TransitionTo(StartState);
    }


    private void HandleConfirmClick()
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


    // public void HandleResetCards()
    // {
    //     Resources require = new() { Gold = 2 };
    //     if (ProfileSerice.gResources.Enough(require))
    //     {
    //         OnRefreshCards?.Invoke();
    //         ProfileSerice.gResources.Subtract(require);
    //     }
    // }


    // public void SpawnEnemies()
    // {
    //     // OnSpawnEnemies?.Invoke(LevelService.LevelSelected.CurrentWave);
    //     // 
    //     // foreach (var slot in LevelService.LevelSelected.CurrentWave.Slots)
    //     // {
    //     //     if (slot.position < Tilemap.EnemyCells.Count)
    //     //     {
    //     //         var cell = Tilemap.EnemyCells.ElementAt(slot.position);
    //     //         var so = slot.character;

    //     //         var target = SpawnCharacter(so, cell);
    //     //         if (target != null)
    //     //         {
    //     //             target.Init("Enemy", "Player");
    //     //             EnemyObjects[cell] = target;
    //     //         }
    //     //     }
    //     // }
    // }

    // public void SpawnPlayers()
    // {
    //     // foreach (var pair in PlayerMapSO)
    //     // {
    //     //     var cell = pair.Key;
    //     //     var so = pair.Value;
    //     //     var target = SpawnCharacter(so, cell);

    //     //     if (target != null)
    //     //     {
    //     //         target.Init("Player", "Enemy");
    //     //         PlayerObjects[cell] = target;
    //     //     }
    //     // }
    // }



    // public TargetController SpawnCharacter(CharacterSO so, Vector3Int cell)
    // {
    //     var character = Factory.GetPrefab(so);
    //     if (character == null) return null;

    //     if (!character.TryGetComponent<TargetController>(out var target))
    //     {
    //         target = character.AddComponent<TargetController>();
    //     }

    //     target.SetPosition(Tilemap.CellToWorld(cell));
    //     target.Cell = cell;
    //     target.enabled = false;
    //     return target;
    // }

    // public void ClearMap()
    // {
    //     foreach (var entity in EnemyObjects.Values.ToList().Concat(PlayerObjects.Values.ToList()))
    //     {
    //         if (entity != null && entity.TryGetComponent<TargetController>(out var target))
    //         {
    //             target.Deactive();
    //         }
    //     }

    //     EnemyObjects.Clear();
    //     PlayerObjects.Clear();
    // }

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

    // public void CterCardSelect(ButtonView button, CharacterSO cterSO, Resources resources)
    // {
    //     if (!ProfileSerice.gResources.Enough(resources)) return;

    //     foreach (var cell in Tilemap.ActiveCells)
    //     {
    //         if (!PlayerObjects.TryGetValue(cell, out var _))
    //         {

    //             if (Tilemap.TileGrid == null) return;
    //             var target = SpawnCharacter(cterSO, cell);

    //             if (target != null)
    //             {
    //                 target.Init("Player", "Enemy");
    //                 PlayerObjects[cell] = target;
    //                 PlayerMapSO[cell] = cterSO;

    //                 ProfileSerice.gResources.Subtract(resources);
    //                 button.Hidden();
    //             }
    //             return;
    //         }
    //     }
    // }

}

