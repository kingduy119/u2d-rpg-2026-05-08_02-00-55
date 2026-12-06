



using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using InventoryLib;
using UnityEngine;
using VContainer;

public class LevelService : LevelServiceDB
{
    [Inject] readonly List<WorldLevelDto> AllWorldLevels;

    readonly Dictionary<string, WorldLevelDto> _WorldLevelDict = new();
    LevelDto _LevelSelected;
    public LevelDto Level => _LevelSelected;

    // level data:
    int LevelUnlock = 0;
    int WorldUnlock = 0;
    int WorldIndex = 0;
    public WorldLevelDto CurrentWorld => AllWorldLevels[WorldIndex];
    public bool HasLevelSelected => _LevelSelected != null;
    public bool HasNextWorld => WorldIndex < AllWorldLevels.Count - 1;
    public bool HasPrevWorld => WorldIndex > 0;

    public Action OnChange;

    public override void Start()
    {
        foreach (var world in AllWorldLevels)
        {
            if (world != null && !_WorldLevelDict.ContainsKey(world.Id))
                _WorldLevelDict.Add(world.Id, world);
        }
        _LevelSelected = CurrentWorld.Levels[0];
    }

    public void UnlockNextLevel()
    {
        if (CurrentWorld == null || _LevelSelected == null) return;

        CurrentWorld.UnlockNextLevel(_LevelSelected,
        levelUnlock =>
        {
            LevelUnlock = levelUnlock;
            //  Save to level to db
        },
        unlockNextWorld: () =>
        {
            if (WorldUnlock < AllWorldLevels.Count - 1)
            {
                WorldUnlock++;
                // Save to world to db
            }

        });
    }

    public void SelectLevel(LevelDto levelDto)
    {
        if (levelDto == null || levelDto.Locked) return;
        _LevelSelected = levelDto;
        _LevelSelected.Reset();

        OnChange?.Invoke();
    }

    public void SelectWorld(string worldId)
    {
        if (_WorldLevelDict.TryGetValue(worldId, out var worldLevelDto))
        {
            if (worldLevelDto != null && !worldLevelDto.Locked && worldLevelDto.Levels.Count > 0)
                SelectLevel(worldLevelDto.Levels[0]);
        }
    }

    public void StartSelectedLevel()
    {
        if (_LevelSelected == null) return;

        SceneEvents.ChangeScene?.Invoke(SceneEnums.GamePlay.ToString());
    }

    public void PrevWorld()
    {
        if (!HasPrevWorld) return;

        WorldIndex--;
        OnChange?.Invoke();
    }
    public void NextWorld()
    {
        if (!HasNextWorld) return;

        WorldIndex++;
        OnChange?.Invoke();
    }
}

public class LevelServiceDB : Service
{
    [Inject] readonly protected DBService m_DBService;
    [Inject] readonly protected ProfileSerice m_ProfileService;

    readonly string DBKey = "users-levels";

    public UniTask<bool> SaveWorldLevel(WorldLevelData data, Action onSuccess = null) =>
    m_DBService.Run(() => m_DBService.db.Child(DBKey).Child(m_ProfileService.User.UserId).Child(data.Id)
        .SetRawJsonValueAsync(JsonUtility.ToJson(data))
        .AsUniTask(),
        "SaveWorldLevel",
    onSuccess);

    public UniTask<List<WorldLevelData>> LoadInventory() =>
        m_DBService.Run(action: async () =>
        {
            var userId = m_ProfileService.User?.UserId;
            var snap = await m_DBService.db.Child(DBKey).Child(userId).GetValueAsync().AsUniTask();

            if (!snap.Exists) return null;

            return JsonUtility.FromJson<List<WorldLevelData>>(snap.GetRawJsonValue());

        }, name: "LoadInventory");
}