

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
    [Inject] readonly FactoryService _FactoryService;

    void Awake()
    {
        _progressText.text = "";
        _dataText.text = "";
    }

    void Start() => AsyncLoading().Forget();

    void OnEnable()
    {
        if (_SceneController != null) _SceneController.OnProgress += OnProgress;
    }

    void OnDisable()
    {
        if (_SceneController != null) _SceneController.OnProgress -= OnProgress;
    }

    void OnDestroy()
    {
        _SceneController.UnloadLoading().Forget();
    }

    async UniTask AsyncLoading()
    {
        if (!_SceneController.LoadedAddessable)
            await _SceneController.LoadAddressableAssets();

        if (!_FactoryService.LoadedAssets)
            await _FactoryService.LoadAssets();

        // await _SceneController.LoadingSceneStart();
        await _SceneController.LoadingCurrentScene();
    }

    public void OnProgress(float percent, long downloadedSize, long totalDownloadSize)
    {
        _progressSlider.value = percent;
        _progressText.text = $"{percent * 100:F2}%";
        _dataText.text = $"{SizeFormatter.Format(downloadedSize)} / {SizeFormatter.Format(totalDownloadSize)}";
    }
}