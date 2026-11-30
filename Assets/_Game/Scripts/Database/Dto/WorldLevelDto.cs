using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldLevelDto", menuName = "Level/WorldLevelDto")]
public class WorldLevelDto : ScriptableObject
{
    public string Name;

    public List<LevelDto> Levels;

    public WorldLevelDto PrevWorld;
    public WorldLevelDto NextWorld;
}
