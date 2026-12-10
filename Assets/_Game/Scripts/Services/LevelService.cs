using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Firebase.Database;
using Newtonsoft.Json;
using VContainer;
using VContainer.Unity;

public class LevelService : LevelServiceDB
{
    List<WorldLevelDto> WorldLevels => _WorldLevelDict.Values.ToList();

    int WorldIndex = 0;
    int WorlTotal => _WorldLevelDict.Count;
    public LevelDto LevelSelected;
    public bool HasLevelSelected => LevelSelected != null;
    public bool HasNextWorld => WorldIndex < WorlTotal - 1;
    public bool HasPrevWorld => WorldIndex > 0;
    public WorldLevelDto CurrentWorld => WorldLevels[WorldIndex];

    public Action OnChange;

    public override void Start()
    {
        debug = true;
        Init();
    }

    protected override void Init()
    {
        base.Init();
        if (WorldLevels.Count > 0)
        {
            CurrentWorld.Unlock();
            LevelSelected = CurrentWorld.Levels[0];
        }
    }

    public void UnlockNextLevel()
    {
        if (CurrentWorld == null || LevelSelected == null) return;

        // LevelSelected.UnlockRelatedLevels();

        int levelIdx = CurrentWorld.Levels.IndexOf(LevelSelected);
        if (levelIdx < CurrentWorld.Levels.Count - 1)
        {
            var nextLevelIdx = levelIdx + 1;
            var nextLevel = CurrentWorld.Levels[nextLevelIdx];

            if (nextLevel != null && nextLevel.Unlocked) return;

            CurrentWorld.Levels[nextLevelIdx].Unlock();
            SaveLevelAsync(nextLevel.Data);
            // CurrentWorld.LevelUnlocked += 1;

            // EntryData.Datas[CurrentWorld.Id] = CurrentWorld.WorldLevelData;
            // SaveWorldAsync(CurrentWorld.WorldLevelData).Forget();
        }
        else
        {
            int nextWorldIdx = WorldIndex + 1;
            if (nextWorldIdx < WorlTotal - 1 && AllWorldLevels[nextWorldIdx].Locked)
            {
                var nextWorldLevel = AllWorldLevels[nextWorldIdx];
                nextWorldLevel.Unlock();

                EntryData.Datas[nextWorldLevel.Id] = nextWorldLevel.Data;

                SaveWorldAsync(nextWorldLevel.Data).Forget();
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

    protected WorldLevelEntryData EntryData = new();
    readonly protected Dictionary<string, WorldLevelDto> _WorldLevelDict = new();
    readonly protected Dictionary<string, LevelDto> _LevelDict = new();

    DatabaseReference EndPoint => m_DBService.db.Child(DBKey).Child(m_ProfileService.User.UserId);

    // public UniTask SaveAsync() =>
    //     m_DBService.Run(() => EndPoint
    //         .SetRawJsonValueAsync(JsonConvert.SerializeObject(EntryData))
    //         .AsUniTask(),
    //         "SaveWorldLevel");

    public UniTask SaveWorldAsync(WorldLevelData data) =>
        m_DBService.Run(() => EndPoint
            .Child("Datas")
            .Child(data.Id)
            .SetRawJsonValueAsync(JsonConvert.SerializeObject(data))
            .AsUniTask(),
            "SaveWorldAsync");

    public UniTask SaveLevelAsync(LevelData data) =>
        m_DBService.Run(() => EndPoint
            .Child("Levels")
            .Child(data.Id)
            .SetRawJsonValueAsync(JsonConvert.SerializeObject(data))
            .AsUniTask(),
            "SaveLevelAsync");

    public async UniTask LoadWorldLevels()
    {
        await UniTask.WaitUntil(() => m_DBService != null && m_ProfileService != null && m_ProfileService.User != null);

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
        if (EntryData == null || EntryData.Datas == null) return;

        foreach (var worldData in EntryData.Datas.Values.ToList())
        {
            if (_WorldLevelDict.TryGetValue(worldData.Id, out var worldLevel))
                worldLevel.SyncData(worldData);
        }
    }

    protected virtual void Init()
    {
        foreach (var world in AllWorldLevels)
        {
            if (world != null && !_WorldLevelDict.ContainsKey(world.Id))
            {
                world.Reset();
                _WorldLevelDict.Add(world.Id, world);
            }
        }
    }

}