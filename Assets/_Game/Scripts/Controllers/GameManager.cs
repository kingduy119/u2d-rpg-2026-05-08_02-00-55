using System;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using System.Threading;
using IAPLib;
using UnityEngine.Purchasing;
using System.Collections.Generic;
using AdsLib;

public enum IAPProductKeys
{
    iap_diamon_500
}
public class GameManager : IAsyncStartable, IDisposable
{
    // [Inject] readonly DownloadService _DownloadService;
    [Inject] readonly GameSetting _GameSetting;
    [Inject] readonly SceneController _SceneController;
    [Inject] readonly AuthService _AuthService;
    [Inject] readonly FacebookService _FacebookService;
    [Inject] readonly ProfileSerice _ProfileService;
    [Inject] readonly FactoryService _FactoryService;

    [Inject] readonly IAPManager _IAPManager;
    [Inject] readonly AdsManager _AdsManager;
    [Inject] readonly AdsSettingSO _AdsSettingSO;

    public async UniTask StartAsync(CancellationToken cancellation = default)
    {
        ButtonEvents.OnAuth += OnAuth;

        GameEvents.ButtonClick += GameEvents_ButtonClick;

        _AuthService.OnLoginSuccess += OnLoginSuccess;

        if (_GameSetting.RunFullProcess)
        {
            // await _SceneController.LoadScene(SceneEnums.GameAuth);
            await _AuthService.SignInAnonymouslyAsync(cancellation);
        }

        // _IAPManager.OnFetchProduct += OnFetchProduct;
        // await _IAPManager.ConnectAsync().AsUniTask().AttachExternalCancellation(cancellation);

        // if (_AdsManager != null && _AdsSettingSO != null)
        //     _AdsManager.Init(_AdsSettingSO);
    }

    private void OnFetchProduct(StoreController store)
    {
        var intialProductToFetch = new List<ProductDefinition>
            {
                new(IAPProductKeys.iap_diamon_500.ToString(), ProductType.Consumable),
                // new("wood100", ProductType.Consumable),
                // new("remove_ads", ProductType.NonConsumable)
            };
        store.FetchProducts(intialProductToFetch);
    }

    public void Dispose()
    {
        ButtonEvents.OnAuth -= OnAuth;

        _AuthService.OnLoginSuccess -= OnLoginSuccess;

        _FactoryService.Release();

    }

    private void GameEvents_ButtonClick(GameEventsEnum type)
    {
        switch (type)
        {
            case GameEventsEnum.NavToMenu:
                // _DownloadService.SceneEvents_ChangeScene(SceneEvents.GAME_MENU);
                break;
            default: break;
        }
    }

    private void OnLoginSuccess(string PlayerId) => OnLoginSuccessAsync(PlayerId).Forget();
    async UniTask OnLoginSuccessAsync(string PlayerId)
    {
        var User = await _ProfileService.LoadUserAsync(PlayerId);
        var sceneName = User.FirstLogin ? SceneEnums.GameAuth : SceneEnums.GameMenu;
        _SceneController.LoadScene(sceneName).Forget();
    }


    public void OnAuth(AuthMethods method)
    {
        switch (method)
        {
            case AuthMethods.Anonymously:
                _AuthService.SignInAnonymouslyAsync().Forget();
                break;
            case AuthMethods.Facebook:
                _FacebookService.Login();
                break;
            case AuthMethods.FacebookUnlink:
                _FacebookService.UnlinkFacebookAsync().Forget();
                break;
            case AuthMethods.Logout:
                _AuthService.SignOut();
                break;
            default:
                break;
        }
    }

}

