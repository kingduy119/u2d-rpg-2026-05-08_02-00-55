using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Firebase.Database;
using Newtonsoft.Json;
using Unity.Collections;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class LevelService : LevelServiceDB
{

    int WorldIndex = 0;
    int WorlTotal => _WorldLevelDict.Count;
    public bool HasLevelSelected => LevelSelected != null;
    public bool HasNextWorld => WorldIndex < WorlTotal - 1;
    public bool HasPrevWorld => WorldIndex > 0;

    public LevelDto LevelSelected;
    List<WorldLevelDto> WorldLevels => _WorldLevelDict.Values.ToList();
    public WorldLevelDto CurrentWorld => WorldLevels[WorldIndex];

    public override void Start()
    {
        debug = true;
        GameEvents.WorldLevelUnlock += WorldLevelUnlock;
        GameEvents.LevelUnlock += LevelUnlock;

        Init();
    }

    public override void Dispose()
    {
        GameEvents.WorldLevelUnlock -= WorldLevelUnlock;
        GameEvents.LevelUnlock -= LevelUnlock;
    }

    void Init()
    {
        _WorldLevelDict = AllWorldLevels
            .Where(x => x != null)
            .GroupBy(x => x.Id)
            .ToDictionary(x => x.Key, x => x.First());

        if (_WorldLevelDict.Count > 0)
        {
            CurrentWorld.Unlock();
            LevelSelected = CurrentWorld.Levels[0];
        }
    }

    void WorldLevelUnlock(WorldLevelDto worldDto)
    {
        if (EntryData.WorldLevels.Keys.Contains(worldDto.Id)) return;

        var data = worldDto.Data;
        EntryData.WorldLevels[worldDto.Id] = data;
        SaveWorldAsync(data).Forget();
    }
    void LevelUnlock(LevelDto level)
    {
        if (EntryData.Levels.Keys.Contains(level.Id)) return;

        var data = level.Data;
        EntryData.Levels[level.Id] = data;
        SaveLevelAsync(data).Forget();
    }

    public void UnlockNextLevel()
    {
        if (CurrentWorld == null || LevelSelected == null) return;


        int levelIdx = CurrentWorld.Levels.IndexOf(LevelSelected);
        if (levelIdx < CurrentWorld.Levels.Count - 1)
        {
            var nextLevelIdx = levelIdx + 1;
            var nextLevel = CurrentWorld.Levels[nextLevelIdx];

            if (nextLevel != null && nextLevel.Unlocked) return;

            CurrentWorld.Levels[nextLevelIdx].Unlock();
        }
        else
        {
            int nextWorldIdx = WorldIndex + 1;
            if (nextWorldIdx < WorlTotal && WorldLevels[nextWorldIdx].Locked)
            {
                var nextWorldLevel = WorldLevels[nextWorldIdx];
                nextWorldLevel.Unlock();

                EntryData.WorldLevels[nextWorldLevel.Id] = nextWorldLevel.Data;

            }
        }
    }

    public void SelectWorld(string worldId)
    {
        if (_WorldLevelDict.TryGetValue(worldId, out var worldLevelDto))
        {
            if (worldLevelDto != null && !worldLevelDto.Locked && worldLevelDto.Levels.Count > 0)
                LevelSelected = worldLevelDto.Levels[0]; // SelectLevel(worldLevelDto.Levels[0]);
        }
    }

    public void StartSelectedLevel()
    {
        if (LevelSelected == null) return;

        LevelSelected.ResetState();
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
    readonly string DBKey = "users-levels";
    [Inject] readonly protected DBService m_DBService;
    [Inject] readonly protected ProfileSerice m_ProfileService;
    [Inject] protected readonly List<WorldLevelDto> AllWorldLevels;

    public Action OnChange;

    protected WorldLevelEntryData EntryData = new();
    protected Dictionary<string, WorldLevelDto> _WorldLevelDict;
    readonly protected Dictionary<string, LevelDto> _LevelDict = new();

    DatabaseReference EndPoint => m_DBService.db.Child(DBKey).Child(m_ProfileService.User.UserId);
    bool EndPointLoading() => m_DBService != null && m_ProfileService != null && m_ProfileService.User != null;


    public async UniTask SaveWorldAsync(WorldLevelData data)
    {
        await UniTask.WaitUntil(EndPointLoading);

        await m_DBService.Run(() => EndPoint
            .Child("WorldLevels")
            .Child(data.Id)
            .SetRawJsonValueAsync(JsonConvert.SerializeObject(data))
            .AsUniTask(),
            "SaveWorldAsync");
    }


    public async UniTask SaveLevelAsync(LevelData data)
    {
        await UniTask.WaitUntil(EndPointLoading);

        await m_DBService.Run(() => EndPoint
            .Child("Levels")
            .Child(data.Id)
            .SetRawJsonValueAsync(JsonConvert.SerializeObject(data))
            .AsUniTask(),
            "SaveLevelAsync");
    }


    public async UniTask LoadWorldLevels()
    {
        await UniTask.WaitUntil(EndPointLoading);

        await m_DBService.Run(async () =>
        {
            var snap = await m_DBService.db
                .Child(DBKey)
                .Child(m_ProfileService.User.UserId)
                .GetValueAsync().AsUniTask();

            if (snap.Exists)
            {
                EntryData = JsonConvert.DeserializeObject<WorldLevelEntryData>(snap.GetRawJsonValue());
                EntryDataSync();
            }
        },
        "LoadWorldLevel");
    }

    void EntryDataSync()
    {
        if (EntryData == null || EntryData.WorldLevels == null) return;

        foreach (var worldData in EntryData.WorldLevels.Values.ToList())
        {
            if (_WorldLevelDict.TryGetValue(worldData.Id, out var worldLevelDto))
            {
                worldLevelDto.SyncData(EntryData.Levels);
            }

        }

        OnChange?.Invoke();
    }
}