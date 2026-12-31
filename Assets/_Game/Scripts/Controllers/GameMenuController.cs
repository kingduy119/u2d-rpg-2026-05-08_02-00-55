using AdsLib;
using Cysharp.Threading.Tasks;
using InventoryLib;
using VContainer;

public class GameMenuController : Service
{
    [Inject] readonly AdsManager _AdsManager;
    [Inject] readonly ProfileSerice _ProfileSerice;
    [Inject] readonly FactoryService _FactoryService;

    [Inject] readonly InventoryView _InventoryView;
    [Inject] readonly InventoryService _InventoryService;

    public override void PostStart()
    {
        _AdsManager.RandomInterstitalAds();

        InventoryLoad().Forget();
    }

    private async UniTask InventoryLoad()
    {
        await UniTask.WaitUntil(() => _ProfileSerice.User != null);
        await _InventoryService.Load();
    }

    public override void Dispose()
    {
    }
}