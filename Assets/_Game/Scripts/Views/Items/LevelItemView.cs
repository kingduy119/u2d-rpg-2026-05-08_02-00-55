using UnityEngine;

public class LevelItemView : ButtonView
{
    [SerializeField] GameObject _LockedView;
    [SerializeField] GameObject _SelectedView;

    public LevelDto Dto;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void HandleClick()
    {
        if (Dto == null || Dto.Locked) return;

        ButtonEvents.OnSelectLevel?.Invoke(this, Dto);
        Selected();
    }

    public void Init(LevelDto dto)
    {
        Dto = dto;
        SetLock(Dto.Locked);
    }

    public void SetLock(bool isShow)
    {
        if (_LockedView) _LockedView.SetActive(isShow);
    }

    public override void Selected()
    {
        base.Selected();
        if (_SelectedView) _SelectedView.SetActive(true);
    }
    public override void UnSelected()
    {
        base.UnSelected();
        if (_SelectedView) _SelectedView.SetActive(false);
    }


}
