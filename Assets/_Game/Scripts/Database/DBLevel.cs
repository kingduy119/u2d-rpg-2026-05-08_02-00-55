using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

public class LevelData
{
    public string Id;
    public string Name;
    public bool Locked;
}

[Serializable]
public class WorldLevelData
{
    public string Id;
    public string Name;
    public bool Locked;
    // public List<int> UnlockedLevels;
    public int LevelUnlocked;
    public int MaxLevel;
}

[Serializable]
public class WorldLevelEntryData
{
    public int WorldTotal = 0;
    public int WorldUnlocked = 0;
    public Dictionary<string, WorldLevelData> Datas = new();
}

public class DBLevel : DBRoot
{
    public UserData User;


    public UniTask<bool> SaveWorldLevel(WorldLevelData data, Action onSuccess = null) =>
    Run(() => db.Child("users-levels").Child(User.UserId).Child(data.Id)
        .SetRawJsonValueAsync(JsonUtility.ToJson(data))
        .AsUniTask(),
    onSuccess);

    public UniTask<UserData> LoadUserAsync(string playerId) =>
        Run(async () =>
        {
            var snap = await db.Child("users").Child(playerId).GetValueAsync().AsUniTask();
            return snap.Exists
                ? JsonUtility.FromJson<UserData>(snap.GetRawJsonValue())
                : null;
        });

    public UniTask<bool> SaveUserAsync(UserData data, Action onSuccess = null) =>
    Run(() => db.Child("users").Child(data.UserId)
        .SetRawJsonValueAsync(JsonUtility.ToJson(data))
        .AsUniTask(),
    onSuccess);
}

public class DBRoot : Service
{
    public DatabaseReference db;

    public override void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                db = FirebaseDatabase.DefaultInstance.RootReference;
            }
            else
            {
                Debug.LogError(System.String.Format(
                  "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
            }
        });
    }

    public async UniTask<bool> Run(Func<UniTask> action, Action onSuccess = default)
    {
        try
        {
            await action();
        }
        catch (OperationCanceledException)
        {
            return false; // bị hủy chủ động, không cần log lỗi
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: {e.Message}");
            return false;
        }
        onSuccess?.Invoke();
        return true;

    }

    public async UniTask<T> Run<T>(Func<UniTask<T>> action, T fallback = default)
    {
        try
        {
            return await action();
        }
        catch (OperationCanceledException)
        {
            Debug.LogError($"OperationCanceledException");
            return fallback;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: {e.Message}");
            return fallback;
        }
    }

}