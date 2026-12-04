using TMPro;
using UnityEngine;
using VContainer;

public class BattleTabView : MonoBehaviour
{
    [SerializeField] TMP_Text _TitleTxt;
    [SerializeField] ListView _LevelListView;

    [Inject] readonly LevelService _LevelService;

    public WorldLevelDto WorldLevelDto;

    ButtonView _SelectedButton;

    void Start()
    {
        UpdateView();
    }

    void OnEnable()
    {
        ButtonEvents.OnSelectLevel += OnSelectLevel;
    }

    void OnDisable()
    {
        ButtonEvents.OnSelectLevel -= OnSelectLevel;
    }

    void OnSelectLevel(ButtonView buttonView, LevelDto levelDto)
    {
        if (_SelectedButton != null)
            _SelectedButton.UnSelected();

        _LevelService.SelectLevel(levelDto);
        _SelectedButton = buttonView;
    }

    void UpdateView()
    {
        _LevelListView.ClearChilds();
        for (int i = 1; i <= WorldLevelDto.Levels.Count; i++)
        {
            var levelDto = WorldLevelDto.Levels[i - 1];
            if (levelDto != null)
                levelDto.NextLevel = i < WorldLevelDto.Levels.Count ? WorldLevelDto.Levels[i] : null;

            var item = _LevelListView.CreateItem();
            item.SetText(i.ToString());

            if (item.TryGetComponent<LevelItemView>(out var levelItemView))
                levelItemView.Init(levelDto);
        }
    }
}
