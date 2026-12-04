



using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class LevelService : Service
{
    [Inject] readonly List<WorldLevelDto> AllWorldLevels;

    readonly Dictionary<string, WorldLevelDto> _WorldLevelDict = new();
    LevelDto _levelDto;
    public LevelDto Level => _levelDto;
    public LevelDto SelectedLevel => _levelDto;

    // level data:
    WorldLevelDto CurrentWorld;


    public override void Start()
    {
        foreach (var world in AllWorldLevels)
        {
            if (world != null && !_WorldLevelDict.ContainsKey(world.Id))
                _WorldLevelDict.Add(world.Id, world);
        }
        CurrentWorld = AllWorldLevels[0];
    }

    public void UnlockNextLevel()
    {
        if (CurrentWorld == null || SelectedLevel == null) return;
        CurrentWorld.UnlockNextLevel(SelectedLevel);
    }

    public void SelectLevel(LevelDto levelDto)
    {
        if (levelDto == null || levelDto.Locked) return;
        _levelDto = levelDto;
        _levelDto.Reset();
    }

    public void SelectWorld(string worldId)
    {
        if (_WorldLevelDict.TryGetValue(worldId, out var worldLevelDto))
        {
            if (worldLevelDto != null && !worldLevelDto.Locked && worldLevelDto.Levels.Count > 0)
                SelectLevel(worldLevelDto.Levels[0]);
        }
    }
}