using TMPro;
using UnityEngine;
using VContainer;

public class GamePlayUIView : MonoBehaviour
{
    [SerializeField] GameObject _startButton;
    [SerializeField] GameObject _confirmPopup;
    [SerializeField] TMP_Text _confirmMessage;

    [SerializeField] ButtonView _SpeedUpButton;

    [Inject] readonly GameManager GameManager;

    public CardSelectView CardSelectView;
    public ListView PlayerHealth;

    void Start()
    {
        GameManager_OnChange();
    }

    void OnEnable()
    {
        if (GameManager != null) GameManager.OnChange += GameManager_OnChange;
        if (_SpeedUpButton) _SpeedUpButton.OnClick += GameManager.GameSpeedUp;
    }

    void OnDisable()
    {
        if (GameManager != null) GameManager.OnChange -= GameManager_OnChange;
        if (_SpeedUpButton) _SpeedUpButton.OnClick -= GameManager.GameSpeedUp;
    }

    void GameManager_OnChange()
    {
        if (_SpeedUpButton) _SpeedUpButton.SetText("x" + GameManager.GameSpeed.ToString());
    }

    public void RefreshListCard()
    {
        if (CardSelectView == null) return;
        CardSelectView.RefreshListCard();
    }

    public void IdleExit()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(false);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(true);

        _startButton.SetActive(false);
    }

    public void IdleEnter()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(true);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(false);

        _startButton.SetActive(true);
        _confirmPopup.SetActive(false);
    }

    public void ShowConfirm(string message = "")
    {
        _confirmMessage.text = message;
        _confirmPopup.SetActive(true);
    }
    public void HideConfirm() => _confirmPopup.SetActive(false);
}