using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GamePlayUIView : MonoBehaviour
{
    [SerializeField] GameObject _startButton;
    [SerializeField] GameObject _confirmPopup;
    [SerializeField] TMP_Text _confirmMessage;
    [SerializeField] TMP_Text _goldResetText;

    public CardSelectView CardSelectView;
    public ListView PlayerHealth;


    public void RefreshListCard()
    {
        if (CardSelectView == null) return;
        CardSelectView.RefreshListCard();
    }

    public void IdleExit()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(false);

        _startButton.SetActive(false);
    }

    public void IdleEnter()
    {
        if (CardSelectView != null) CardSelectView.gameObject.SetActive(true);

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