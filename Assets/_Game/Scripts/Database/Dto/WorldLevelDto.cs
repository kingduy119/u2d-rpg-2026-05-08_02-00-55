using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldLevelDto", menuName = "Level/WorldLevelDto")]
public class WorldLevelDto : ScriptableObject
{

    public string Id;
    public string Name;
    public bool Locked = true;

    public List<LevelDto> Levels;
    public List<WorldLevelDto> RelatedWorlds;

    public int LevelUnlocked;
    public int MaxLevel => Levels != null ? Levels.Count : 0;

    public void UnlockNextLevel(LevelDto levelDto, Action OnSuccess = null, Action OnMaxLevel = null)
    {
        if (levelDto == null) return;

        levelDto.UnlockRelatedLevels();

        if (levelDto.NextLevel != null && levelDto.NextLevel.Locked) // Auto set NextLevel at LevelSercie
        {
            levelDto.NextLevel.Unlock();
            LevelUnlocked = Levels.IndexOf(levelDto.NextLevel);
            OnSuccess?.Invoke();
        }

        if (Levels.IndexOf(levelDto) < Levels.Count - 1) return;
        UnlockRelatedWorlds();

        OnMaxLevel?.Invoke();
    }

    private void UnlockRelatedWorlds()
    {
        foreach (var world in RelatedWorlds)
            if (world) world.Unlock();
    }

    public void Unlock()
    {
        Locked = true;
        LevelUnlocked = 0;
        if (Levels != null && Levels.Count > 0) Levels[LevelUnlocked].Unlock();
    }

    public WorldLevelData WorldLevelData => new()
    {
        Id = Id,
        Name = Name,
        Locked = Locked,
        LevelUnlocked = LevelUnlocked,
        MaxLevel = MaxLevel
    };
}
