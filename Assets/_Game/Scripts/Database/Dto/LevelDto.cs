using System;
using System.Collections.Generic;
using Characters;
using UnityEngine;

[Serializable]
public class LevelData
{
    public string Id;
    public string Name;
    // public bool Locked;
}

[CreateAssetMenu(fileName = "LevelDto", menuName = "Level/LevelDto")]
public class LevelDto : ScriptableObject
{
    public string Id;
    public bool Locked;
    public bool Unlocked => !Locked;
    public List<Wave> Waves;
    public ResourceData Reward;
    public LevelDto NextLevel;

    public List<LevelDto> RelatedLevels;

    private int iWave = 0;
    public Wave CurrentWave => Waves[iWave];

    public void Reset()
    {
        Locked = true;
    }

    public void ResetState()
    {
        iWave = 0;
    }
    public bool NextWave()
    {
        iWave++;
        return iWave < Waves.Count;
    }

    public void Unlock()
    {
        Locked = false;
        GameEvents.LevelUnlock?.Invoke(this);
    }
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

    public LevelData Data => new()
    {
        Id = Id,
        Name = name,
    };
}
