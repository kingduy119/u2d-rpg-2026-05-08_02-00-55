



public class LevelService
{
    // int _wave = 0;
    LevelDto _levelDto;

    // public Resources WaveResource => _levelDto.Waves[_wave].Reward;
    public LevelDto Level => _levelDto;

    public void LoadLevel(LevelDto levelDto)
    {
        _levelDto = levelDto;
        _levelDto.Reset();
        // _wave = 0;
    }
}