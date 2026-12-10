using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using VContainer;

public class BattleTabView : MonoBehaviour
{
    [SerializeField] TMP_Text _WorldName;
    [SerializeField] ListView _LevelListView;

    [SerializeField] ButtonView _StartButton;
    [SerializeField] ButtonView _PrevButton;
    [SerializeField] ButtonView _NextButotn;

    [Inject] readonly LevelService _LevelService;


    ButtonView _SelectedButton;

    void Start()
    {
        // UpdateView();
        // _LevelService.LoadWorldLevels().Forget();

        _LevelListView.ClearChilds();
        LoadData().Forget();
    }

    async UniTaskVoid LoadData()
    {
        await _LevelService.LoadWorldLevels();
        UpdateView();
    }

    void OnEnable()
    {
        ButtonEvents.OnSelectLevel += OnSelectLevel;

        if (_LevelService == null) return;

        _LevelService.OnChange += UpdateView;
        if (_StartButton) _StartButton.OnClick += _LevelService.StartSelectedLevel;
        if (_PrevButton) _PrevButton.OnClick += _LevelService.PrevWorld;
        if (_NextButotn) _NextButotn.OnClick += _LevelService.NextWorld;
    }

    void OnDisable()
    {
        ButtonEvents.OnSelectLevel -= OnSelectLevel;

        if (_LevelService == null) return;

        _LevelService.OnChange -= UpdateView;
        if (_StartButton) _StartButton.OnClick -= _LevelService.StartSelectedLevel;
        if (_PrevButton) _PrevButton.OnClick -= _LevelService.PrevWorld;
        if (_NextButotn) _NextButotn.OnClick -= _LevelService.NextWorld;
    }

    void OnSelectLevel(ButtonView buttonView, LevelDto levelDto)
    {
        if (levelDto == null || levelDto.Locked) return;

        if (_SelectedButton != null)
            _SelectedButton.Enable();

        _LevelService.LevelSelected = levelDto;
        _SelectedButton = buttonView;
    }

    void UpdateView()
    {
        var levels = _LevelService.CurrentWorld.Levels;

        _LevelListView.ClearChilds();
        for (int i = 1; i <= levels.Count; i++)
        {
            var levelDto = levels[i - 1];
            if (levelDto == null) continue;

            var item = _LevelListView.CreateItem();
            item.SetText(i.ToString());
            if (item.TryGetComponent<LevelItemView>(out var levelItemView))
                levelItemView.Init(levelDto);

            levelDto.NextLevel = i < levels.Count ? levels[i] : null;
        }

        if (_WorldName) _WorldName.text = _LevelService.CurrentWorld.Name;
        if (_StartButton) _StartButton.SetInteractable(_LevelService.HasLevelSelected);
        if (_PrevButton) _PrevButton.SetActive(_LevelService.HasPrevWorld);
        if (_NextButotn) _NextButotn.SetActive(_LevelService.HasNextWorld);
    }
}
