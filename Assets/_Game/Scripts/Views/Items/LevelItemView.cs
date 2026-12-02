using UnityEngine;
using UnityEngine.UI;

// [RequireComponent(typeof(ItemView))]
public class LevelItemView : ButtonView
{
    [SerializeField] Image _LockIcon;
    [SerializeField] LevelDto _Dto;
    // ItemView _ItemView;

    public LevelDto Dto
    {
        get => _Dto;
        set
        {
            _Dto = value;
            SetLock(!_Dto.Unlocked);
        }
    }

    protected override void Awake()
    {
        base.Awake();
        // _ItemView = GetComponent<ItemView>();
    }

    protected override void HandleClick()
    {
        ButtonEvents.LevelItemClick?.Invoke(Dto);
    }

    public void SetLock(bool isShow)
    {
        if (_LockIcon) _LockIcon.gameObject.SetActive(isShow);
    }
}
