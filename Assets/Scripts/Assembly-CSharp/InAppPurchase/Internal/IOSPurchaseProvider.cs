using System;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class IOSPurchaseProvider : IPurchaseProvider
	{
		private const string BRIDGE_DELEGATE_GAMEOBJECT_NAME = "IOSPurchaseBridge_callback";

		private const char SEPARATOR_CHAR = ';';

		private static readonly char[] SEPARATOR_FOR_STRING_SPLIT;

		private IInAppManager _inAppManager;

		private PurchaseDelegate _purchaseDelegate;

		private ItemRestoredDelegate _itemRestoredDelegate;

		private CheckedItemRestoredDelegate _checkedItemRestoredDelegate;

		private ProductInfoRequestDelegate _productRequestDelegate;

		private RestorePurchaseFinishedDelegate _restorePurchaseFinishedDelegate;

		private IPurchaseValidationServer _purchaseValidationServer;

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

		public bool RestoreNonConsumablePurchases(string[] productIds)
		{
			return false;
		}

		private string ArrayToString(string[] array)
		{
			return null;
		}

		private void HandlePurchaseEnded(string message, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private void HandlePurchase(string productId, string transactionId, string transactionRecieptBase64, InternalPurchaseResult internalPurchaseResult)
		{
		}

		private void HandleRestore(string productId, string transactionId, string transactionRecieptBase64)
		{
		}

		private void InvokeItemRestore(string productId, string transactionId)
		{
		}

		private void InvokeCheckedItemRestore(string productId, string transactionId, string transactionRecieptBase64)
		{
		}

		private void ValidateTransaction(string productId, string transactionReciptBase64, [NotNull] Action<IPurchaseValidationResult> completeHandler)
		{
		}

		private bool TryParsePurchaseEndedMessage(string message, out string productId, out string transactionId, out string transactionRecieptBase64)
		{
			productId = null;
			transactionId = null;
			transactionRecieptBase64 = null;
			return false;
		}

		private bool TryParseProductInfo(string message, out ProductRequestResultInfo[] productInfo)
		{
			productInfo = null;
			return false;
		}

		private InternalPurchaseResult GetProperPurchaseResult(string errorCode)
		{
			return InternalPurchaseResult.Completed;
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

		private void PurchaseFailed(string message)
		{
		}

		private void RestoreFinished(string message)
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

		private static void IOSPurchaseBridge_Init()
		{
		}

		private static bool IOSPurchaseBridge_CanMakePayments()
		{
			return false;
		}

		private static void IOSPurchaseBridge_RunProductsRequest(string productIdsList)
		{
		}

		private static bool IOSPurchaseBridge_StartPurchase(string productId)
		{
			return false;
		}

		private static void IOSPurchaseBridge_FinishTransaction(string productId, string transactionId)
		{
		}

		private static bool IOSPurchaseBridge_RestoreNonConsumablePurchases()
		{
			return false;
		}

		private static bool IOSPurchaseBridge_EnableDebugLogs(string enabledBoolString)
		{
			return false;
		}
	}
}
