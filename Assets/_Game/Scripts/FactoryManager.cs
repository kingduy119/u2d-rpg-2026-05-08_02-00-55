using System.Collections.Generic;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine;
using Characters;
using Weapons;
using Cysharp.Threading.Tasks;


public class FactoryService : FactoryManager
{

}

public class FactoryManager
{
    public bool LoadedAssets = false;
    protected readonly AddressableLoader loader = new();
    // private readonly Factory<ProjectSO, Projectile> projectiles = new("ProjectFactory");
    // private readonly Factory<CharacterSO, Character> characters = new("CharacterFactory");
    private readonly Factory<string, Character> _characters = new("Character Factory");
    private readonly Factory<string, Projectile> _projectiles = new("Projectile Factory");

    // public Projectile GetPrefab(ProjectSO type) => projectiles.GetObject(type);
    // public Character GetPrefab(CharacterSO type) => characters.GetObject(type);
    public Character GetPrefab(CharacterSO type) => _characters.GetObject(type.name);
    public Projectile GetPrefab(ProjectSO type) => _projectiles.GetObject(type.name);


    public async UniTask LoadAssets()
    {
        var handle = loader.LoadAssetsAsync(AddressableLabels.FactoryKeys);
        await handle.ToUniTask();

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            OnCompeleted(handle.Result);
        }
        LoadedAssets = true;
    }

    protected void OnCompeleted(IList<GameObject> results)
    {
        for (int i = 0; i < results.Count; i++)
        {
            var go = results[i];
            if (go.TryGetComponent<Projectile>(out var projectile))
            {
                _projectiles.AddPrefab(projectile.SO.name, projectile);
            }
            else if (go.TryGetComponent<Character>(out var character))
            {
                _characters.AddPrefab(character.SO.name, character);
            }
        }
    }

    public void ClearPool()
    {
        _projectiles.ClearPool();
        _characters.ClearPool();
    }

    public void Release()
    {
        loader.Release();
    }
}