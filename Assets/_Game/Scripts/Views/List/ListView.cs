

using System;
using System.Collections.Generic;
using UnityEngine;

public class ListView : MonoBehaviour
{
    [SerializeField] ItemView _ItemPrefab;

    private string _ItemName = "ItemView";
    public List<GameObject> GetItems()
    {
        List<GameObject> result = new();
        foreach (Transform child in transform)
            result.Add(child.gameObject);

        return result;
    }

    public List<T> GetItemInChild<T>(string path) where T : Component
    {
        List<T> result = new();
        foreach (Transform child in transform)
        {
            Transform item = child.Find(path);

            if (item != null && item.TryGetComponent<T>(out var component))
            { result.Add(component); }
        }

        return result;
    }

    public List<T> LoopItemInChild<T>(string itemName = "ItemView", Action<T> callback = null) where T : Component
    {
        _ItemName = itemName;
        List<T> result = new();

        foreach (Transform child in transform)
        {
            var obj = child.Find(_ItemName);
            if (obj == null || !obj.TryGetComponent<T>(out var item)) continue;

            callback?.Invoke(item);
            result.Add(item);
        }
        return result;
    }

    public void LoopItemInChild<T>(Action<T> callback = null)
    {
        foreach (Transform child in transform)
        {
            if (child.gameObject.TryGetComponent<T>(out var item)) continue;
            callback?.Invoke(item);
        }
    }

    public void ClearChilds()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    public ItemView CreateItem()
    {
        return Instantiate(_ItemPrefab, transform);
    }
}