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

    public void UnlockWorld()
    {
        Locked = true;
        if (Levels != null && Levels.Count > 0) Levels[0].UnlockLevel();
    }
}
