using UnityEngine;
using TMPro;
using VContainer;
using Cysharp.Threading.Tasks;
using System;


public class FormCreateNameView : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private ButtonView submitButton;


    [Inject] readonly ProfileSerice _ProfileSerice;
    [Inject] readonly SceneController _SceneController;

    bool _isCreating;

    void Start()
    {
        submitButton.OnClick = OnSubmitClicked;
    }

    private void OnSubmitClicked()
    {
        if (_isCreating) return;

        string nickname = inputField.text.Trim();
        if (!string.IsNullOrEmpty(nickname)) CreateOneAsync(nickname).Forget();
        else Debug.LogWarning("Name cannot be empty.");
    }

    // async UniTask CreateOneAsync(string nickname)
    // {
    //     Debug.Log($"nickname: {nickname}");
    //     _isCreating = true;
    //     await _ProfileSerice.CreateNickname(nickname);
    //     await _SceneController.LoadScene(SceneEnums.GameMenu);
    // }
    async UniTask CreateOneAsync(string nickname)
    {
        try
        {
            Debug.Log($"ProfileService: {_ProfileSerice == null}");
            Debug.Log($"SceneController: {_SceneController == null}");

            if (_ProfileSerice == null || _SceneController == null)
                return;

            await _ProfileSerice.CreateNickname(nickname);

            await _SceneController.LoadScene(SceneEnums.GameMenu);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}

