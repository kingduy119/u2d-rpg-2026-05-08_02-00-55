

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

    [Inject] readonly DownloadService _downloadService;

    void Awake()
    {
        _progressText.text = "";
        _dataText.text = "";
    }

    private void Start()
    {
        _downloadService?.StartLoading().Forget();
    }

    void OnEnable()
    {
        if (_downloadService == null) return;
        _downloadService.OnProgress += OnProgress;
    }

    void OnDisable()
    {
        if (_downloadService == null) return;
        _downloadService.OnProgress -= OnProgress;
    }

    public void OnProgress(float percent, long downloaded, long total)
    {
        _progressSlider.value = percent;
        _progressText.text = $"{percent * 100:F2}%";
        _dataText.text = $"{SizeFormatter.Format(downloaded)} / {SizeFormatter.Format(total)}";
    }
}