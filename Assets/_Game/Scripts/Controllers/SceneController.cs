
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

public class SceneController
{
    long totalSize;
    long downloadedSize = 0;
    float percentComplete = 0f;
    string _sceneName = SceneEnums.GameLoading.ToString();

    public Action<float, long, long> OnProgress; // (percent, downloaded, totalSize)

    public bool LoadedAddessable = false;
    private AsyncOperationHandle<SceneInstance> _currentSceneHandle;
    private AsyncOperationHandle<SceneInstance> _loadingSceneHandle;

    public async UniTask LoadScene(SceneEnums sceneName)
    {
        _sceneName = sceneName.ToString();

        // To Loading Scene
        var handle = Addressables.LoadSceneAsync(
            SceneEnums.GameLoading.ToString(),
            UnityEngine.SceneManagement.LoadSceneMode.Single,
            activateOnLoad: true
        );
        await handle.ToUniTask();

        if (handle.Status == AsyncOperationStatus.Succeeded)
            _loadingSceneHandle = handle;
        else
            Debug.Log("Failed to load scene Loading");

        await UnloadHandle(_currentSceneHandle);
    }

    public async UniTask UnloadLoading() => await UnloadHandle(_loadingSceneHandle);

    public async UniTask LoadingCurrentScene()
    {
        var handle = Addressables.LoadSceneAsync(
            _sceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single,
            activateOnLoad: false
        );

        await HandleProgress(handle, "Load Scene Failed");
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            await UniTask.Delay(500);
            await handle.Result.ActivateAsync();
            _currentSceneHandle = handle;
        }
        else
            Debug.Log($"Failed to load scene {_sceneName}");

        await UnloadHandle(_loadingSceneHandle);
    }

    async UniTask LoadingSceneStart()
    {
        var handle = Addressables.LoadSceneAsync(
            _sceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single,
            activateOnLoad: false
        );
        await HandleProgress(handle, "Load Scene Failed");

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            await UniTask.Delay(500);
            await handle.Result.ActivateAsync();
        }

        Addressables.Release(handle);
    }

    public async UniTask LoadAddressableAssets()
    {
        var getSizeHandle = Addressables.GetDownloadSizeAsync(AddressableLabels.DefaultPacks);
        var totalSize = await getSizeHandle.ToUniTask();
        if (totalSize > 0)
        {
            var downloadHandle = Addressables.DownloadDependenciesAsync(AddressableLabels.DefaultPacks, Addressables.MergeMode.Union);
            await HandleProgress(downloadHandle, "Download Failed");

            Addressables.Release(downloadHandle);
        }
        Addressables.Release(getSizeHandle);

        LoadedAddessable = true;
    }

    async UniTask HandleProgress(AsyncOperationHandle handle, string message)
    {
        while (!handle.IsDone)
        {
            var status = handle.GetDownloadStatus();
            downloadedSize = status.DownloadedBytes;
            totalSize = status.TotalBytes;
            percentComplete = status.Percent;

            OnProgress?.Invoke(percentComplete, downloadedSize, totalSize);
            await UniTask.Delay(500);
        }

        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.Log(message);
        }
        else
        {
            var finalStatus = handle.GetDownloadStatus();
            downloadedSize = finalStatus.DownloadedBytes;
            percentComplete = 1f;

            OnProgress?.Invoke(percentComplete, downloadedSize, totalSize);
        }

        await UniTask.Delay(500);
    }

    async UniTask UnloadHandle(AsyncOperationHandle<SceneInstance> handle)
    {
        if (!handle.IsValid()) return;
        await Addressables.UnloadSceneAsync(handle);
    }
}


public static class AddressableLabels
{
    public const string Default = "default";
    public const string Inventory = "inventory_pack";
    public const string Character = "character_pack";
    public const string Projectile = "projectile_pack";

    public static readonly string[] DefaultPacks =
    {
        Default,
        Inventory,
        Character
    };

    public static readonly string[] FactoryKeys =
    {
        Inventory,
        Character,
        Projectile
    };
}