using UnityEngine;
using UnityEngine.UI;

// [RequireComponent(typeof(ItemView))]
public class LevelItemView : ButtonView
{
    [SerializeField] GameObject _LockedView;
    [SerializeField] LevelDto _Dto;
    // ItemView _ItemView;

    public LevelDto Dto
    {
        get => _Dto;
        set
        {
            _Dto = value;
            SetLock(_Dto.Locked);
        }
    }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void HandleClick()
    {
        ButtonEvents.LevelItemClick?.Invoke(Dto);
    }

    public void SetLock(bool isShow)
    {
        if (_LockedView) _LockedView.SetActive(isShow);
    }
}
