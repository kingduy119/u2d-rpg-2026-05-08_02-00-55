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
        if (Levels != null && Levels.Count > 0) Levels[0].Unlock();
    }

    public void SyncData(WorldLevelData data)
    {
        Locked = false;
        for (int i = 0; i < data.LevelUnlocked; i++)
        {
            if (i < Levels.Count && Levels[i] != null) Levels[i].Unlock();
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
    public int WorldTotal = 0;
    public int WorldUnlocked = 0;
    public Dictionary<string, WorldLevelData> Datas = new();
}


