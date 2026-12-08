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
        // Disable();
        SetShow(_SelectedView, false);
        ButtonEvents.OnSelectLevel?.Invoke(this, Dto);
    }

    public void Init(LevelDto dto)
    {
        Dto = dto;
        // SetLock(Dto.Locked);
        SetShow(_LockedView, Dto.Locked);
        SetShow(_SelectedView, false);
        SetInteractable(Dto.Locked);
    }

    public void SetLock(bool isShow)
    {
        if (_LockedView) _LockedView.SetActive(isShow);
    }

    public void SetShow(GameObject obj, bool isShow)
    {
        if (obj) obj.SetActive(isShow);
    }

    // public override void Enable()
    // {
    //     base.Enable();
    //     // SetShow(_SelectedView, false);
    // }

    // public override void Disable()
    // {
    //     // SetShow(_SelectedView, true);
    //     base.Disable();
    // }
}
