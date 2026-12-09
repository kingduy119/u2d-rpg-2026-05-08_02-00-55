using UnityEngine;

public class LevelItemView : ButtonView
{
    [SerializeField] GameObject _LockedView;
    [SerializeField] GameObject _SelectedView;

    public LevelDto Dto;

    protected override void HandleClick()
    {
        ButtonEvents.OnSelectLevel?.Invoke(this, Dto);
        Disable();
    }

    public void Init(LevelDto dto)
    {
        Dto = dto;
        if (Dto == null) return;

        SetShow(_LockedView, Dto.Locked);
        SetShow(_SelectedView, false);
        SetInteractable(!Dto.Locked);
    }

    public override void Enable()
    {
        SetShow(_SelectedView, false);
    }
    public override void Disable()
    {
        SetShow(_SelectedView, true);
    }

    void SetLock(bool isShow)
    {
        if (_LockedView) _LockedView.SetActive(isShow);
    }

    void SetShow(GameObject obj, bool isShow)
    {
        if (obj) obj.SetActive(isShow);
    }
}
