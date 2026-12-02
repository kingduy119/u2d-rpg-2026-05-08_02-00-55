using TMPro;
using UnityEngine;
using VContainer;

public class BattleTabView : MonoBehaviour
{
    [SerializeField] TMP_Text _TitleTxt;
    [SerializeField] ListView _LevelListView;

    [Inject] readonly LevelService _LevelService;

    public WorldLevelDto WorldLevelDto;

    void Start()
    {
        UpdateView();
    }

    void OnEnable()
    {
        ButtonEvents.LevelItemClick += LevelItemClick;
    }

    void OnDisable()
    {
        ButtonEvents.LevelItemClick -= LevelItemClick;
    }

    private void LevelItemClick(LevelDto levelDto)
    {
        if (levelDto && levelDto.Unlocked) _LevelService.LoadLevel(levelDto);
    }

    void UpdateView()
    {
        _LevelListView.ClearChilds();
        for (int i = 1; i <= WorldLevelDto.Levels.Count; i++)
        {
            var levelDto = WorldLevelDto.Levels[i - 1];
            var item = _LevelListView.CreateItem();
            item.SetText(i.ToString());

            if (item.TryGetComponent<LevelItemView>(out var levelItemView))
                levelItemView.Dto = levelDto;
        }
    }
}
