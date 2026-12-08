using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldLevelDto", menuName = "Level/WorldLevelDto")]
public class WorldLevelDto : ScriptableObject
{

    public string Id;
    public string Name;
    public bool Locked;
    public int LevelUnlocked;
    public int MaxLevel => Levels != null ? Levels.Count : 0;

    // public List<int> UnlockedLevels = new();
    public List<LevelDto> Levels;
    public List<WorldLevelDto> RelatedWorlds;

    public void Reset()
    {
        Locked = true;
        foreach (var level in Levels) level.Reset();
    }

    public void Unlock()
    {
        Locked = true;
        LevelUnlocked = 1;
        // UnlockedLevels.Add(0);
        if (Levels != null && Levels.Count > 0) Levels[0].Unlock();
    }

    public WorldLevelData WorldLevelData => new()
    {
        Id = Id,
        Name = Name,
        Locked = Locked,
        // UnlockedLevels = UnlockedLevels,
        LevelUnlocked = LevelUnlocked,
        MaxLevel = MaxLevel
    };
}
