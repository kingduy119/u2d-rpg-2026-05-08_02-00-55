using TMPro;
using UnityEngine;
using VContainer;

public class GamePlayUIView : MonoBehaviour
{
    [SerializeField] GameObject _confirmPopup;
    [SerializeField] TMP_Text _confirmMessage;
    [SerializeField] TMP_Text _waveText;

    [Header("Buttons:")]
    [SerializeField] ButtonView _startButton;
    [SerializeField] ButtonView _refreshCardsButton;
    [SerializeField] ButtonView _confirmButton;
    [SerializeField] ButtonView _SpeedUpButton;

    [Inject] readonly GamePlayController _GamePlay;
    [Inject] readonly ProfileSerice _Profile;

    public CardSelectView CardSelectView;
    public ListView PlayerHealth;

    void Start()
    {
        OnChange();
    }

    void OnEnable()
    {
        if (_GamePlay != null)
        {
            _GamePlay.OnChange += OnChange;
            _GamePlay.OnIdleStateEnter += OnIdleStateEnter;
            _GamePlay.OnPlayStateEnter += OnPlayStateEnter;
            _GamePlay.OnNoticeMatch += OnNoticeMatch;

            _startButton.OnClick += _GamePlay.StartWave;
            _SpeedUpButton.OnClick += _GamePlay.GameSpeedUp;
            _confirmButton.OnClick += _GamePlay.HandleConfirmClick;
            _refreshCardsButton.OnClick += RefreshCardClick;
        }
    }

    void OnDisable()
    {
        if (_GamePlay != null)
        {
            _GamePlay.OnChange -= OnChange;
            _GamePlay.OnIdleStateEnter -= OnIdleStateEnter;
            _GamePlay.OnPlayStateEnter -= OnPlayStateEnter;
            _GamePlay.OnNoticeMatch -= OnNoticeMatch;

            _startButton.OnClick -= _GamePlay.StartWave;
            _SpeedUpButton.OnClick -= _GamePlay.GameSpeedUp;
            _confirmButton.OnClick -= _GamePlay.HandleConfirmClick;
            _refreshCardsButton.OnClick -= RefreshCardClick;
        }
    }

    void OnChange()
    {
        if (_GamePlay != null && _SpeedUpButton) _SpeedUpButton.SetText("x" + _GamePlay.GameSpeed.ToString());

    }
    void OnIdleStateEnter()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(true);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(false);

        _startButton.SetActive(true);
        _confirmPopup.SetActive(false);

        RefreshCards();
    }
    void OnPlayStateEnter()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(false);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(true);

        _startButton.SetActive(false);
    }

    void RefreshCardClick()
    {
        Resources resetResource = new() { Gold = 2 };
        if (_Profile != null && _Profile.gResources.Enough(resetResource))
        {
            RefreshCards();
            _Profile.gResources.Subtract(resetResource);
        }
    }

    public void RefreshCards()
    {
        if (CardSelectView != null) CardSelectView.RefreshListCard();
    }

    public void OnNoticeMatch(string message = "")
    {
        _confirmMessage.text = message;
        _confirmPopup.SetActive(true);
    }
    public void HideConfirm() => _confirmPopup.SetActive(false);
}