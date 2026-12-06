using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class ButtonView : MonoBehaviour
{
    [SerializeField] protected TMP_Text _Text;
    protected Button _Button;
    public Action OnClick;

    protected virtual void Awake()
    {
        _Button = GetComponent<Button>();
    }

    protected virtual void Start() { }

    protected virtual void OnEnable()
    {
        _Button.onClick.AddListener(HandleClick);
    }

    protected virtual void OnDisable()
    {
        _Button.onClick.RemoveListener(HandleClick);
    }

    protected virtual void HandleClick()
    {
        OnClick?.Invoke();
    }

    public void SetInteractable(bool interactable) => _Button.interactable = interactable;
    public void SetActive(bool active) => gameObject.SetActive(active);
    public void SetText(string text)
    {
        if (_Text != null) _Text.text = text;
    }

    public virtual void Enable() => _Button.interactable = true;
    public virtual void Disable() => _Button.interactable = false;
    public virtual void Selected() => _Button.interactable = false;
    public virtual void UnSelected() => _Button.interactable = true;
    public virtual void Hidden() => gameObject.SetActive(false);
    public virtual void Visible() => gameObject.SetActive(true);
}

