using System;
using UnityEngine;
using VContainer.Unity;
using VContainer;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using IAPLib;
using Core;
using Unity.Services.Authentication;


public class ProfileSerice : Service
{
    [Inject] readonly DBService m_DBService;

    public Action<ProfileSerice> OnChange;

    // Global Data
    public UserData User { get; private set; }
    public ResourceData UserResource { get; private set; }

    // Gameplay Data
    public Resources gResources { get; private set; } = new();

    public async UniTask<UserData> LoadUserAsync(string PlayerId)
    {
        User = await m_DBService.LoadUserAsync(PlayerId);
        if (User != null)
        {
            UserResource = await m_DBService.LoadUserResourceAsync(User);
            OnChange?.Invoke(this);
        }
        return User;
    }

    public void ClaimRewards(List<RewardItem> rewards)
    {
        foreach (var reward in rewards)
        {
            UserResource.Add(reward);
        }

        OnChange?.Invoke(this);
        m_DBService.SaveUserResourceAsync(User, UserResource).Forget();
    }

    public void ClaimRewards(ResourceData reward)
    {
        UserResource += reward;
        m_DBService.SaveUserResourceAsync(User, UserResource).Forget();
    }

    public void PurchaseItem(
        ShopItemDto item,
        Action<List<RewardItem>> onSuccess = null,
        Action onFailure = null)
    {
        if (item == null || item.PurchaseResource == null) return;

        if (UserResource < item.PurchaseResource)
        {
            Debug.LogWarning("Not enough resources to purchase the item.");
            return;
        }
        UserResource -= item.PurchaseResource;
        OnChange?.Invoke(this);

        onSuccess?.Invoke(item.Rewards);
    }

    public async UniTask CreateUser(string nickname)
    {
        User = new()
        {
            UserId = AuthenticationService.Instance.PlayerId,
            Nickname = nickname,
        };
        UserResource = new();
        await m_DBService.SaveUserAsync(User);
        await m_DBService.SaveUserResourceAsync(User, UserResource);
        OnChange?.Invoke(this);
    }
}

