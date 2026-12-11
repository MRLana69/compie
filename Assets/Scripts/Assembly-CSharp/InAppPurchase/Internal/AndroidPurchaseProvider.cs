using Kiloo.Common.Backend.PurchaseValidation;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class AndroidPurchaseProvider : IPurchaseProvider
	{
		private const string BRIDGE_DELEGATE_GAMEOBJECT_NAME = "AndroidPurchaseBridge_callback";

		private const string FINISHED_TRANSACTION_ID_PREFIX = "SHOULD_CONSUME_";

		private const string FINISHED_PURCHASE_TOKEN_PREFIX = "SHOULD_CONSUME_TOKEN_";

		private const string SEPARATOR_CHAR = ";";

		private static readonly char[] SEPARATOR_FOR_STRING_SPLIT;

		private InitDelegate _initDelegate;

		private PurchaseDelegate _purchaseDelegate;

		private ItemRestoredDelegate _itemRestoredDelegate;

		private CheckedItemRestoredDelegate _checkedItemRestoredDelegate;

		private ItemRefundedDelegate _itemRefundedDelegate;

		private ProductInfoRequestDelegate _productRequestDelegate;

		private RestorePurchaseFinishedDelegate _restorePurchaseFinishedDelegate;

		private IInAppManager _inAppManager;

		private IPurchaseValidationServer _purchaseValidationServer;

		private string _iapAPIKey;

		private AndroidJavaObject _iabInstance;

		private GameObject _callbackGameObject;

		public bool IsValidationServerSpecified => false;

		public void Init(IInAppManager inAppManager, IPurchaseValidationServer purchaseValidationServer)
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

		public void FinishPurchase(string productId, string transactionId, string purchaseToken)
		{
		}

		private string ProductIDsAsString(string[] productIds)
		{
			return null;
		}

		private string ProductIsConsumableAsString(string[] productIds)
		{
			return null;
		}

		public bool RestoreNonConsumablePurchases(string[] productIds)
		{
			return false;
		}

		private void InitSuccessful()
		{
		}

		private void InitFailed()
		{
		}

		private void ProductRequestSuccessful(string message)
		{
		}

		private void ProductRequestFailed()
		{
		}

		private void PurchasePurchased(string message)
		{
		}

		private void PurchaseRestored(string message)
		{
		}

		private void PurchaseRefunded(string message)
		{
		}

		private void PurchaseFailed(string message)
		{
		}

		private void RestoreFinished(string message)
		{
		}

		private void ConsumeFinished(string message)
		{
		}

		private void HandlePurchaseEnded(string message, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private bool HasTransactionBeenMadeInGame(string productId, string transactionId)
		{
			return false;
		}

		private void HandleRestore(string productId, string transactionId, string cookie, string receipt)
		{
		}

		private void InvokeItemRestore(string productId, string transactionId, string cookie)
		{
		}

		private void InvokeCheckedItemRestore(string productId, string transactionId, string cookie, string receipt)
		{
		}

		private void HandleRefund(string productId, string transactionId, string cookie)
		{
		}

		private void HandleCancel(string productId, string transactionId, string cookie, string receipt)
		{
		}

		private void HandleDefaultCases(InternalPurchaseResult internalPurchaseResult, string productId, string transactionId, string cookie, string receipt)
		{
		}

		private void HandlePurchase(string productId, string transactionId, string cookie, string receipt, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private InternalPurchaseResult GetProperPurchaseResult(string errorCode)
		{
			return InternalPurchaseResult.Completed;
		}

		private bool TryParseProductInfo(string message, out ProductRequestResultInfo[] productInfo)
		{
			productInfo = null;
			return false;
		}

		private bool TryParsePurchaseEndedMessage(string message, out string productId, out string transactionId, out string purchaseSignature, out string cookie, out string receipt)
		{
			productId = null;
			transactionId = null;
			purchaseSignature = null;
			cookie = null;
			receipt = null;
			return false;
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
