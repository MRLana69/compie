using System.Collections.Generic;
using InAppPurchase.Internal;
using Kiloo.Common.Backend.PurchaseValidation;

namespace InAppPurchase
{
	public class InAppPurchaseProvider : IPurchaseProvider, IInAppManager
	{
		private IPurchaseProvider _provider;

		private IAPPluginInitializationState _currentInitializationState;

		private IInAppManager _inAppManager;

		private Dictionary<string, ProductRequestResultInfo> _latestProductInfo;

		private static InAppPurchaseProvider _instance;

		public static InAppPurchaseProvider instance => null;

		public bool isInstanced => false;

		public static bool IsValidationSupportedOnCurrentPlatform => false;

		public bool IsValidationServerSpecified => false;

		private InAppPurchaseProvider()
		{
		}

		public ProductRequestResultInfo[] GetLatestRequestedProductInfo()
		{
			return null;
		}

		public bool TryGetLatestRequestedProductInfoForProductId(string productId, out ProductRequestResultInfo productInfo)
		{
			productInfo = default;
			return false;
		}

		public void Init(IInAppManager inAppManager, IPurchaseValidationServer purchaseValidationServer = null)
		{
		}

		public bool CanMakePurchases()
		{
			return false;
		}

		public void RequestProductInfo(string[] productIds)
		{
		}

		public bool StartPurchase(string productId)
		{
			return false;
		}

		public bool StartPurchase(string productId, string cookie)
		{
			return false;
		}

		public bool RestoreNonConsumablePurchases(string[] productIds)
		{
			return false;
		}

		public void FinishPurchase(string productId, string transactionId, string purchaseToken)
		{
		}

		public void InitFinishedCallback(bool success)
		{
		}

		public string getInAppAPIKey()
		{
			return null;
		}

		public IsIAPConsumableValue IsProductConsumable(string productID)
		{
			return IsIAPConsumableValue.Consumable;
		}

		public void ProductInfoRequestCallback(bool success, ProductRequestResultInfo[] productInfo)
		{
		}

		public void PurchaseRequestCallback(string productId, string transactionId, string transationIdBase64, string cookie, PurchaseResult result, IPurchaseValidationResult validationResult)
		{
		}

		public void ItemRestoredCallback(string productId, string transactionId, string cookie)
		{
		}

		public void CheckedItemRestoredCallback(string productId, string transactionId, string cookie, IPurchaseValidationResult validationResult)
		{
		}

		public void ItemRefundedCallback(string productid, string transactionid, string cookie, IPurchaseValidationResult validationResult)
		{
		}

		public void RestoreRequestFinishedCallback(RestoreFinishedResult result)
		{
		}

		private static void LogError(string msg)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
