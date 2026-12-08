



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
    LevelDto _LevelSelected;

    List<WorldLevelDto> WorldLevels => _WorldLevelDict.Values.ToList();

    int WorldIndex = 0;
    int WorlTotal => _WorldLevelDict.Count;
    public bool HasLevelSelected => _LevelSelected != null;
    public bool HasNextWorld => WorldIndex < WorlTotal - 1;
    public bool HasPrevWorld => WorldIndex > 0;
    public WorldLevelDto CurrentWorld => WorldLevels[WorldIndex];
    public LevelDto LevelSelected => _LevelSelected;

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
            _LevelSelected = CurrentWorld.Levels[0];
        }
    }

    public void UnlockNextLevel()
    {
        if (CurrentWorld == null || _LevelSelected == null) return;

        _LevelSelected.UnlockRelatedLevels();

        int levelIdx = CurrentWorld.Levels.IndexOf(_LevelSelected);
        if (levelIdx < CurrentWorld.Levels.Count - 1)
        {
            var nextLevelIdx = levelIdx + 1;
            CurrentWorld.Levels[nextLevelIdx].Unlock();
            CurrentWorld.LevelUnlocked = nextLevelIdx + 1;


            EntryData.Datas[CurrentWorld.Id] = CurrentWorld.WorldLevelData;
        }
        else
        {
            int nextWorldIdx = WorldIndex + 1;
            if (nextWorldIdx < WorlTotal - 1 && AllWorldLevels[nextWorldIdx].Locked)
            {
                var nextWorldLevel = AllWorldLevels[nextWorldIdx];
                nextWorldLevel.Unlock();

                // EntryData.WorldUnlocked = nextWorldIdx;
                EntryData.Datas[nextWorldLevel.Id] = nextWorldLevel.WorldLevelData;

                SaveWorldAsync(nextWorldLevel.WorldLevelData).Forget();
            }
        }

        SaveWorldAsync(CurrentWorld.WorldLevelData).Forget();
    }

    public void SelectLevel(LevelDto levelDto)
    {
        if (levelDto == null || levelDto.Locked) return;
        _LevelSelected = levelDto;
        // _LevelSelected.Reset();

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
    readonly string DBKey = "users-levels";

    [Inject] readonly protected DBService m_DBService;
    [Inject] readonly protected ProfileSerice m_ProfileService;
    [Inject] protected readonly List<WorldLevelDto> AllWorldLevels;

    protected WorldLevelEntryData EntryData;
    readonly protected Dictionary<string, WorldLevelDto> _WorldLevelDict = new();
    readonly protected Dictionary<string, LevelDto> _LevelDict = new();

    DatabaseReference EndPoint => m_DBService.db.Child(DBKey).Child(m_ProfileService.User.UserId);

    public UniTask SaveAsync() =>
        m_DBService.Run(() => EndPoint
            .SetRawJsonValueAsync(JsonConvert.SerializeObject(EntryData))
            .AsUniTask(),
            "SaveWorldLevel");

    public UniTask SaveWorldAsync(WorldLevelData data) =>
        m_DBService.Run(() => EndPoint
            .Child("Datas")
            .SetRawJsonValueAsync(JsonConvert.SerializeObject(data))
            .AsUniTask(),
            "SaveWorldAsync");

    public async UniTask LoadWorldLevels()
    {
        if (EntryData != null) return;

        await UniTask.WaitUntil(() => m_DBService != null && m_ProfileService != null && m_ProfileService.User != null);

        var test = m_DBService.Run(async () =>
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
        if (EntryData.Datas == null) return;

        foreach (var item in EntryData.Datas)
        {
            if (_WorldLevelDict.TryGetValue(item.Key, out var world))
            {
                for (int i = 0; i <= world.LevelUnlocked; i++)
                {
                    if (i < world.Levels.Count) world.Levels[i].Unlock();
                }
            }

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