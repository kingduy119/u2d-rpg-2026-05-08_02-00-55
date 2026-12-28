



using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SceneController
{
    long totalSize;
    // bool HasSyncAssets;
    long downloadedSize = 0;
    float percentComplete = 0f;
    string _sceneName = SceneEvents.GAME_AUTH;
    public Action<float, long, long> OnProgress;

    public async UniTask LoadScene(SceneEnums sceneName)
    {
        _sceneName = sceneName.ToString();

        // To Loading Scene
        var handle = Addressables.LoadSceneAsync(
            SceneEvents.GAME_LOADING,
            UnityEngine.SceneManagement.LoadSceneMode.Single,
            activateOnLoad: true
        );
        await handle.ToUniTask();
        Addressables.Release(handle);
    }

    public async UniTask LoadingSceneStart()
    {
        var loadSceneHandle = Addressables.LoadSceneAsync(
            _sceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single,
            activateOnLoad: false
        );
        await HandleProgress(loadSceneHandle, "Load Scene Failed");

        if (loadSceneHandle.Status == AsyncOperationStatus.Succeeded)
        {
            await UniTask.Delay(500);
            await loadSceneHandle.Result.ActivateAsync();
        }

        Addressables.Release(loadSceneHandle);
    }

    public async UniTask LoadAddressableAssets()
    {
        var getSizeHandle = Addressables.GetDownloadSizeAsync(AddressableLabels.DefaultPacks);
        try
        {
            var totalSize = await getSizeHandle.ToUniTask();
            if (totalSize > 0)
            {
                var downloadHandle = Addressables.DownloadDependenciesAsync(AddressableLabels.DefaultPacks, Addressables.MergeMode.Union);
                await HandleProgress(downloadHandle, "Download Failed");

                Addressables.Release(downloadHandle);
            }
        }
        finally
        {
            // await _factoryService.LoadAssets();
            Addressables.Release(getSizeHandle);
        }
    }

    private async UniTask HandleProgress(AsyncOperationHandle handle, string message)
    {
        while (!handle.IsDone)
        {
            var status = handle.GetDownloadStatus();
            downloadedSize = status.DownloadedBytes;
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
}


public static class AddressableLabels
{
    public const string Default = "default";
    public const string Inventory = "inventory_pack";
    public const string Character = "character_pack";
    public const string Projectile = "projectile_pack";

    public static readonly string[] DefaultPacks =
    {
        "default",
        "inventory_pack",
        "character_pack",
        "projectile_pack"
    };
}