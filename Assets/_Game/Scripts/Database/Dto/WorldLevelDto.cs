using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldLevelDto", menuName = "Level/WorldLevelDto")]
public class WorldLevelDto : ScriptableObject
{

    public string Id;
    public bool Locked = true;
    public List<LevelDto> Levels;

    public WorldLevelDto PrevWorld;
    public WorldLevelDto NextWorld;

    public void UnlockNextLevel(LevelDto levelDto)
    {
        if (levelDto == null) return;

        levelDto.UnlockRelatedLevels();

        if (levelDto.NextLevel != null)
            levelDto.NextLevel.Unlock();

        if (Levels.IndexOf(levelDto) >= Levels.Count - 1 && NextWorld != null)
        {
            NextWorld.UnlockWorld();
        }
    }

    public void UnlockWorld()
    {
        Locked = true;
        if (Levels != null && Levels.Count > 0) Levels[0].Unlock();
    }
}
