using System;
using System.Collections.Generic;
using Characters;
using Mono.Cecil;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDto", menuName = "Level/LevelDto")]
public class LevelDto : ScriptableObject
{
    public string Name;
    public bool Unlocked;
    public ResourceData Reward;
    public List<Wave> Waves;
    [SerializeField] List<LevelDto> UnlockLevels;

    private int iWave = 0;
    public Wave CurrentWave => Waves[iWave];

    public void Reset() => iWave = 0;
    public bool NextWave()
    {
        iWave++;
        return iWave < Waves.Count;
    }
    public void UnlockNextLevels()
    {
        foreach (var level in UnlockLevels)
            if (level) level.Unlocked = true;
    }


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

}
