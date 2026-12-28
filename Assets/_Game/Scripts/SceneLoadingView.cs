

using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class SceneLoadingView : MonoBehaviour
{
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TMP_Text _progressText;
    [SerializeField] private TMP_Text _dataText;

    [Inject] readonly SceneController _SceneController;

    void Awake()
    {
        _progressText.text = "";
        _dataText.text = "";
    }

    private void Start()
    {
        _SceneController.LoadingSceneStart().Forget();
    }

    void OnEnable()
    {
        if (_SceneController != null) _SceneController.OnProgress += OnProgress;
    }

    void OnDisable()
    {
        if (_SceneController != null) _SceneController.OnProgress -= OnProgress;
    }

    public void OnProgress(float percent, long downloadedSize, long totalDownloadSize)
    {
        _progressSlider.value = percent;
        _progressText.text = $"{percent * 100:F2}%";
        _dataText.text = $"{SizeFormatter.Format(downloadedSize)} / {SizeFormatter.Format(totalDownloadSize)}";
    }
}