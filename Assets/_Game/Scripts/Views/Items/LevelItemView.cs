using UnityEngine;

public class LevelItemView : ButtonView
{
    [SerializeField] GameObject _LockedView;
    [SerializeField] GameObject _SelectedView;

    [SerializeField] bool _seleted = false;
    [SerializeField] bool _locked = true;

    public bool Seledted
    {
        get => _seleted;
        set
        {
            _seleted = value;
            SetShow(_SelectedView, _seleted);
        }
    }
    public bool Locked
    {
        get => _locked;
        set
        {
            _locked = value;
            SetShow(_LockedView, _locked);
        }
    }

    public LevelDto Dto;

    void OnValidate()
    {
        SetShow(_SelectedView, Seledted);
        SetShow(_LockedView, Locked);
    }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void HandleClick()
    {
        ButtonEvents.OnSelectLevel?.Invoke(this, Dto);
        Disable();
    }

    public void Init(LevelDto dto)
    {
        Dto = dto;
        if (Dto == null) return;

        Locked = Dto.Locked;
        Seledted = false;
        UpdateView();
    }

    void UpdateView()
    {
        SetShow(_SelectedView, Seledted);
        SetShow(_LockedView, Locked);
        SetInteractable(!Locked);
    }

    public override void Enable()
    {
        Seledted = false;
    }
    public override void Disable()
    {
        Seledted = true;
    }

    void SetShow(GameObject obj, bool isShow)
    {
        if (obj) obj.SetActive(isShow);
    }
}
