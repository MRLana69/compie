using Kiloo.Common.Backend.PurchaseValidation;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class KindlePurchaseProvider : MonoBehaviour, IPurchaseProvider
	{
		private const string BRIDGE_DELEGATE_GAMEOBJECT_NAME = "KindleInAppCallback";

		private const string FINISHED_TRANSACTION_ID_PREFIX = "SHOULD_CONSUME_";

		private const string SEPARATOR_CHAR = ";";

		private static readonly char[] SEPARATOR_FOR_STRING_SPLIT;

		private PurchaseDelegate _purchaseDelegate;

		private ItemRestoredDelegate _itemRestoredDelegate;

		private ItemRefundedDelegate _itemRefundedDelegate;

		private ProductInfoRequestDelegate _productRequestDelegate;

		private RestorePurchaseFinishedDelegate _restorePurchaseFinishedDelegate;

		private AndroidJavaObject _iabInstance;

		private GameObject _callbackGameObject;

		public bool IsValidationServerSpecified => false;

		public GameObject CreateCallbackGameObject()
		{
			return null;
		}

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

		public bool RestoreNonConsumablePurchases(string[] productIds)
		{
			return false;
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

		public void ProductRequestSuccessful(string message)
		{
		}

		public void ProductRequestFailed(string message)
		{
		}

		public void ProductRestoredSuccessfully(string message)
		{
		}

		public void ProductRestoreFinished()
		{
		}

		public void ProductRestoreFailed()
		{
		}

		public void ProductRestoreFinishedButNothingHasBeenRestored()
		{
		}

		public void ProductPurchasedSuccessfully(string message)
		{
		}

		public void ProductPurchaseInvalidId(string message)
		{
		}

		public void ProductPurchaseFailed(string message)
		{
		}

		public void ProductRefunded(string message)
		{
		}

		private void ValidateTransaction(string productId, string transactionId, string transactionRecieptBase64, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private void HandlePurchaseEnded(string message, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private void HandleRestore(string productId, string transactionId)
		{
		}

		private void HandleRefund(string productId, string transactionId, string cookie)
		{
		}

		private void HandleDefaultCase(string productId, string transactionId, string transactionRecieptBase64, string cookie, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private bool TryParseProductInfo(string message, out ProductRequestResultInfo[] productInfo)
		{
			productInfo = null;
			return false;
		}

		private bool TryParsePurchaseEndedMessage(string message, out string productId, out string transactionId)
		{
			productId = null;
			transactionId = null;
			return false;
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
