using System;
using System.Collections.Generic;
using Characters;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDto", menuName = "Level/LevelDto")]
public class LevelDto : ScriptableObject
{
    public string Id;
    public bool Locked;
    public List<Wave> Waves;
    public ResourceData Reward;
    public LevelDto NextLevel;

    public List<LevelDto> RelatedLevels;

    private int iWave = 0;
    public Wave CurrentWave => Waves[iWave];

    public void Reset()
    {
        Locked = true;
        iWave = 0;
    }
    public bool NextWave()
    {
        iWave++;
        return iWave < Waves.Count;
    }

    public void Unlock() => Locked = false;
    public void UnlockRelatedLevels()
    {
        foreach (var level in RelatedLevels)
            if (level) level.Unlock();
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
