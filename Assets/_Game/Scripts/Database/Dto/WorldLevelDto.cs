using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldLevelDto", menuName = "Level/WorldLevelDto")]
public class WorldLevelDto : ScriptableObject
{

    public string Id;
    public string Name;
    public bool Locked;
    public int LevelUnlocked;
    public int MaxLevel => Levels != null ? Levels.Count : 0;

    public List<LevelDto> Levels;
    public List<WorldLevelDto> RelatedWorlds;

    public void Reset()
    {
        Locked = true;
        for (int i = 0; i < Levels.Count; i++)
        {
            var level = Levels[i];
            if (level == null) continue;

            level.Reset();
        }
    }

    public void Unlock()
    {
        Locked = true;
        GameEvents.WorldLevelUnlock?.Invoke(this);

        if (Levels[0] != null) Levels[0].Unlock();

        // LevelUnlocked = 1;
        // if (Levels != null && Levels.Count > 0) Levels[0].Unlock();
    }

    public void SyncData(WorldLevelData data)
    {
        Locked = false;
        for (int i = 0; i < data.LevelUnlocked; i++)
        {
            if (i < Levels.Count && Levels[i] != null) Levels[i].Unlock();
        }
    }
    public void SyncData(Dictionary<string, LevelData> levels)
    {
        foreach (var leveldto in Levels)
        {
            if (leveldto != null && levels.Keys.Contains(leveldto.Id)) leveldto.Unlock();
        }
    }

    public WorldLevelData Data => new()
    {
        Id = Id,
        Name = Name,
        Locked = Locked,
        LevelUnlocked = LevelUnlocked,
        MaxLevel = MaxLevel
    };
}

[Serializable]
public class WorldLevelData
{
    public string Id;
    public string Name;
    public bool Locked;
    public int LevelUnlocked;
    public int MaxLevel;
}

[Serializable]
public class WorldLevelEntryData
{
    // public int WorldTotal = 0;
    // public int WorldUnlocked = 0;
    // public Dictionary<string, WorldLevelData> Datas = new();
    public Dictionary<string, WorldLevelData> WorldLevels = new();
    public Dictionary<string, LevelData> Levels = new();
}


