using TMPro;
using UnityEngine;
using VContainer;
using Cysharp.Threading.Tasks;

public class GamePlayUIView : MonoBehaviour
{
    [SerializeField] GameObject _startButton;
    [SerializeField] GameObject _confirmPopup;
    [SerializeField] TMP_Text _confirmMessage;
    [SerializeField] TMP_Text _waveText;


    [SerializeField] ButtonView _SpeedUpButton;

    [Inject] readonly GamePlayController _GamePlay;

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
            _GamePlay.OnNoticeMatch += OnNoticeMatch;
            _GamePlay.OnRefreshCards += OnRefreshCards;

            if (_SpeedUpButton) _SpeedUpButton.OnClick += _GamePlay.GameSpeedUp;
        }
    }

    void OnDisable()
    {
        if (_GamePlay != null)
        {
            _GamePlay.OnChange -= OnChange;
            _GamePlay.OnNoticeMatch = OnNoticeMatch;
            _GamePlay.OnRefreshCards -= OnRefreshCards;

            if (_SpeedUpButton) _SpeedUpButton.OnClick -= _GamePlay.GameSpeedUp;
        }
    }

    void OnChange()
    {
        if (_GamePlay != null && _SpeedUpButton) _SpeedUpButton.SetText("x" + _GamePlay.GameSpeed.ToString());

        ShowStateUI().Forget();
    }

    public void OnRefreshCards()
    {
        if (CardSelectView != null) CardSelectView.RefreshListCard();
    }

    async UniTask ShowStateUI()
    {
        Debug.Log("ShowStateUI");
        await UniTask.WaitUntil(() => _GamePlay != null && _GamePlay.States != null);

        if (_GamePlay.States.CurrentState is GamePlayStartState)
            ShowPlayStateUI();
        else //GamePlayIdleState
            ShowIdleStateUI();

        Debug.Log($"ShowStateUI Done: {_GamePlay.States.CurrentState is GamePlayStartState}");
    }

    public void ShowPlayStateUI() // public void IdleExit()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(false);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(true);

        _startButton.SetActive(false);
    }

    public void ShowIdleStateUI() // public void IdleEnter()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(true);
        if (_SpeedUpButton != null) _SpeedUpButton.gameObject.SetActive(false);

        _startButton.SetActive(true);
        _confirmPopup.SetActive(false);
    }

    // public void ShowConfirm(string message = "")
    public void OnNoticeMatch(string message = "")
    {
        _confirmMessage.text = message;
        _confirmPopup.SetActive(true);
    }
    public void HideConfirm() => _confirmPopup.SetActive(false);
}