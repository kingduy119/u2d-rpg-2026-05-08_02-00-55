using System;
using System.Collections.Generic;
using Characters;
using Mono.Cecil;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDto", menuName = "Level/LevelDto")]
public class LevelDto : ScriptableObject
{
    public string Id;
    public bool Locked = true;
    [SerializeField] List<LevelDto> LockedLevel;
    public List<Wave> Waves;
    public ResourceData Reward;


    private int iWave = 0;
    public Wave CurrentWave => Waves[iWave];

    public void Reset() => iWave = 0;
    public bool NextWave()
    {
        iWave++;
        return iWave < Waves.Count;
    }

    public void UnlockLevel() => Locked = false;
    public void UnlockNextLevels()
    {
        foreach (var level in LockedLevel)
            if (level) level.UnlockLevel();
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
