using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VContainer;
using Cysharp.Threading.Tasks;


public class FormCreateNameView : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private ButtonView submitButton;


    [Inject] readonly ProfileSerice _ProfileSerice;
    [Inject] readonly SceneController _SceneController;

    void OnEnable()
    {
        submitButton.OnClick += OnSubmitClicked;
    }
    void OnDisable()
    {
        submitButton.OnClick -= OnSubmitClicked;
    }

    private void OnSubmitClicked()
    {
        string nickname = inputField.text.Trim();
        if (!string.IsNullOrEmpty(nickname))
        {
            _ProfileSerice?.ChangeNickname(nickname,
            onSuccess: () => _SceneController.LoadScene(SceneEnums.GameMenu).Forget());

        }
        else
        {
            Debug.LogWarning("Name cannot be empty.");
        }
    }
}