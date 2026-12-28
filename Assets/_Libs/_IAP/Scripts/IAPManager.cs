using System;
using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;


namespace IAPLib
{
    public class IAPManager : IAPPurchaseHandle
    {
        public event Action<StoreController> OnFetchProduct;
        public StoreController Controller => _StoreController;

        public async Task ConnectAsync(string env = "develop")
        {
            try
            {
                // var option = new InitializationOptions().SetEnvironmentName(env);
                // await UnityServices.InitializeAsync(option);

                _StoreController ??= UnityIAPServices.StoreController();

                if (_StoreController == null) return;

                RegisteEvents();
                await _StoreController.Connect();
                OnFetchProduct?.Invoke(_StoreController);
            }
            catch (Exception e)
            {
                Debug.LogError($"[IAP] Connect failed: {e}");
            }
        }

        public void BuyProduct(string productId)
        {
            if (!string.IsNullOrEmpty(productId))
            {
                _StoreController.PurchaseProduct(productId);
            }
            else
            {
                Debug.LogWarning("Invalid product key: " + productId);
            }
        }
    }
}
