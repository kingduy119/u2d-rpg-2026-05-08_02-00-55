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

    public WorldLevelDto PrevWorld;
    public WorldLevelDto NextWorld;
    public List<WorldLevelDto> RelatedWorlds;

    public void UnlockNextLevel(LevelDto levelDto, Action<int> onUnlock, Action unlockNextWorld = null)
    {
        if (levelDto == null) return;

        levelDto.UnlockRelatedLevels();

        if (levelDto.NextLevel != null) // Auto set at LevelSercie
        {
            levelDto.NextLevel.Unlock();
            onUnlock?.Invoke(Levels.IndexOf(levelDto.NextLevel));
        }

        if (Levels.IndexOf(levelDto) < Levels.Count - 1) return;
        UnlockRelatedWorlds();

        unlockNextWorld?.Invoke();
    }

    private void UnlockRelatedWorlds()
    {
        foreach (var world in RelatedWorlds)
            if (world) world.Unlock();
    }

    public void Unlock()
    {
        Locked = true;
        if (Levels != null && Levels.Count > 0) Levels[0].Unlock();
    }
}
