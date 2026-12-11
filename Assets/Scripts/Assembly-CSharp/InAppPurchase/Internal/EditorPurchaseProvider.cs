using System.Collections;
using System.Collections.Generic;
using Kiloo.Common.Backend.PurchaseValidation;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class EditorPurchaseProvider : IPurchaseProvider
	{
		private const float INITIALIZE_FAIL_CHANCE = 0f;

		private const float PRODUCTREQUEST_FAIL_CHANCE = 0f;

		private const float PRODUCTREQUEST_DELAY = 0f;

		private const float PRODUCTREQUEST_INVALID_CHANCE = 0f;

		private const float PURCHASE_DELAY = 0f;

		private const float PURCHASE_FAIL_CHANCE = 0f;

		private static readonly string[] DUMMY_PRICES_LOCALIZED;

		private static readonly bool USE_SINGLE_RESTORE_INSTEAD_OF_PURCHASE;

		private PurchaseDelegate _purchaseDelegate;

		private ProductInfoRequestDelegate _productRequestDelegate;

		private ItemRestoredDelegate _itemRestoredDelegate;

		private RestorePurchaseFinishedDelegate _restorePurchaseFinishedDelegate;

		private IPurchaseValidationServer _purchaseValidationServer;

		private IInAppManager _inAppManager;

		private MonoBehaviour _coroutineBehaviour;

		public static readonly List<string> LIST_OF_IDS_TO_RESTORE;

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

		private IEnumerator ProductRequestCoroutine(string[] productIds)
		{
			return null;
		}

		private IEnumerator PurchaseCoroutine(string productId)
		{
			return null;
		}

		private IEnumerator RestoreCoroutine(string[] productIds)
		{
			return null;
		}
	}
}
