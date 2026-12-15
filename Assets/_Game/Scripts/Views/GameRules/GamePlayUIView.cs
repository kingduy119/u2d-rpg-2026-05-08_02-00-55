using TMPro;
using UnityEngine;
using VContainer;

public class GamePlayUIView : MonoBehaviour
{
    // [SerializeField] GameObject _startButton;
    [SerializeField] GameObject _confirmPopup;
    [SerializeField] TMP_Text _confirmMessage;
    [SerializeField] TMP_Text _waveText;

    [SerializeField] ButtonView _startButton;
    [SerializeField] ButtonView _refreshCardsButton;
    [SerializeField] ButtonView _SpeedUpButton;

    [Inject] readonly GamePlayController _GamePlay;
    [Inject] readonly ProfileSerice _Profile;
    // [Inject] readonly GamePlayTilemapView Tilemap;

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
            _refreshCardsButton.OnClick -= RefreshCardClick;
        }
    }

    void OnChange()
    {
        if (_GamePlay != null && _SpeedUpButton) _SpeedUpButton.SetText("x" + _GamePlay.GameSpeed.ToString());

        // ShowStateUI().Forget();
    }
    void OnIdleStateEnter()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(true);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(false);

        _startButton.SetActive(true);
        _confirmPopup.SetActive(false);

        RefreshCards();
        // Controller.SpawnEnemies();
        // Controller.SpawnPlayers();
        // Controller.FillResource();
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

    // async UniTask ShowStateUI()
    // {
    //     Debug.Log("ShowStateUI");
    //     await UniTask.WaitUntil(() => _GamePlay != null && _GamePlay.States != null);

    //     if (_GamePlay.States.CurrentState is GamePlayStartState)
    //         ShowPlayStateUI();
    //     else //GamePlayIdleState
    //         ShowIdleStateUI();

    //     Debug.Log($"ShowStateUI Done: {_GamePlay.States.CurrentState is GamePlayStartState}");
    // }

    // public void ShowPlayStateUI() // public void IdleExit()
    // {
    //     if (CardSelectView != null) CardSelectView.gameObject.SetActive(false);
    //     if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(true);

    //     _startButton.SetActive(false);
    // }

    // public void ShowIdleStateUI() // public void IdleEnter()
    // {
    //     if (CardSelectView != null) CardSelectView.gameObject.SetActive(true);
    //     if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(false);

    //     _startButton.SetActive(true);
    //     _confirmPopup.SetActive(false);
    // }

    // public void ShowConfirm(string message = "")
    public void OnNoticeMatch(string message = "")
    {
        _confirmMessage.text = message;
        _confirmPopup.SetActive(true);
    }
    public void HideConfirm() => _confirmPopup.SetActive(false);
}