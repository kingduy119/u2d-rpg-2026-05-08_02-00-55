using System;
using System.Collections.Generic;
using Characters;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDto", menuName = "Level/LevelDto")]
public class LevelDto : ScriptableObject
{

    [Serializable]
    public class Slot
    {
        public int position;
        public CharacterSO character;
    }

    [Serializable]
    public class Wave
    {
        public Resources Reward;
        public List<Slot> Slots = new();
    }

    public string Name;
    public List<Wave> Waves;
}
