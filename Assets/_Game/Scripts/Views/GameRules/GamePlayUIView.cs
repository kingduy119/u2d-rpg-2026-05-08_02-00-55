using Cysharp.Threading.Tasks;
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
    [SerializeField] ButtonView _speedUpButton;

    [Header("Setting Pannel")]
    [SerializeField] ButtonView _resumeGameButton;
    [SerializeField] ButtonView _quitGameButton;

    [Inject] readonly GamePlayController _GamePlay;
    [Inject] readonly ProfileSerice _Profile;
    [Inject] readonly SceneController _SceneController;

    public CardSelectView CardSelectView;
    public ListView _playerHealth;

    void Start()
    {
        OnChange();

        _startButton.OnClick = _GamePlay.StartWave;
        _speedUpButton.OnClick = _GamePlay.GameSpeedUp;
        _confirmButton.OnClick = _GamePlay.HandleConfirmClick;
        _refreshCardsButton.OnClick = RefreshCardClick;
        _quitGameButton.OnClick = OnQuitGame;
    }

    void OnEnable()
    {
        if (_GamePlay != null)
        {
            _GamePlay.OnChange += OnChange;
            _GamePlay.OnIdleStateEnter += OnIdleStateEnter;
            _GamePlay.OnPlayStateEnter += OnPlayStateEnter;
            _GamePlay.OnNoticeMatch += OnNoticeMatch;

            // _startButton.OnClick += _GamePlay.StartWave;
            // _speedUpButton.OnClick += _GamePlay.GameSpeedUp;
            // _confirmButton.OnClick += _GamePlay.HandleConfirmClick;
            // _refreshCardsButton.OnClick += RefreshCardClick;
            // _quitGameButton.OnClick += OnQuitGame;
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

            // _startButton.OnClick -= _GamePlay.StartWave;
            // _speedUpButton.OnClick -= _GamePlay.GameSpeedUp;
            // _confirmButton.OnClick -= _GamePlay.HandleConfirmClick;
            // _refreshCardsButton.OnClick -= RefreshCardClick;
            // _quitGameButton.OnClick -= OnQuitGame;
        }
    }

    void OnQuitGame() => _SceneController.LoadScene(SceneEnums.GameMenu).Forget();

    void OnChange()
    {
        if (_GamePlay != null)
        {
            _speedUpButton.SetText("x" + _GamePlay.GameSpeed.ToString());

            _playerHealth.ClearChilds();
            for (int i = 0; i < _GamePlay.PlayerHealth; i++) _playerHealth.CreateItem();
        }
    }
    void OnIdleStateEnter()
    {
        CardSelectView.gameObject.SetActive(true);
        _speedUpButton.gameObject.SetActive(false);

        _startButton.SetActive(true);
        _confirmPopup.SetActive(false);

        RefreshCards();
    }
    void OnPlayStateEnter()
    {
        CardSelectView.gameObject.SetActive(false);
        _speedUpButton.gameObject.SetActive(true);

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

    public void RefreshCards() => CardSelectView.RefreshListCard();

    public void OnNoticeMatch(string message = "")
    {
        _confirmMessage.text = message;
        _confirmPopup.SetActive(true);
    }
    public void HideConfirm() => _confirmPopup.SetActive(false);
}