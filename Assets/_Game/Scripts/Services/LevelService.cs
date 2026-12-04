



using System;
using System.Collections.Generic;
using VContainer;

public class LevelService : Service
{
    [Inject] readonly List<WorldLevelDto> AllWorldLevels;

    readonly Dictionary<string, WorldLevelDto> _WorldLevelDict = new();
    LevelDto _LevelSelected;
    public LevelDto Level => _LevelSelected;

    // level data:
    int WorldIndex = 0;
    public WorldLevelDto CurrentWorld => AllWorldLevels[WorldIndex];
    public bool HasNextWorld => WorldIndex < AllWorldLevels.Count - 1;
    public bool HasPrevWorld => WorldIndex > 0;
    public bool HasLevelSelected => _LevelSelected != null;

    public Action OnChange;

    public override void Start()
    {
        foreach (var world in AllWorldLevels)
        {
            if (world != null && !_WorldLevelDict.ContainsKey(world.Id))
                _WorldLevelDict.Add(world.Id, world);
        }
    }

    public void SelectLevel(LevelDto levelDto)
    {
        if (levelDto == null || levelDto.Locked) return;
        _LevelSelected = levelDto;
        _LevelSelected.Reset();

        OnChange?.Invoke();
    }

    public void UnlockNextLevel()
    {
        if (CurrentWorld == null || _LevelSelected == null) return;
        CurrentWorld.UnlockNextLevel(_LevelSelected);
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