using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Services;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public abstract class AbstractIAPPurchasesImplementation : IStoreListener
	{
		private const string DeferredFileName = "deferred_iap.json";

		[CompilerGenerated]
		private Action<List<Product>> m_OnProductsRestored;

		[CompilerGenerated]
		private Action m_OnProductsFetched;

		[CompilerGenerated]
		private Action<Product> m_OnDeferredProductArrived;

		protected ConfigurationBuilder _builder;

		protected IExtensionProvider _extensionProvider;

		protected IStoreController _storeController;

		protected List<Product> _lastRestoredProducts;

		protected List<Product> _deferredProducts;

		protected Log _logger;

		protected InitializationState _initializationState;

		private TaskCompletionSource<IAPPurchaseResult> _purchaseInProgress;

		private bool _isInProgress;

		private IAPPurchaseDataEvent _IAPAnalyticsEvent;

		private FileStorage _deferredDataStorage;

		protected DeferredPaymentsData _deferredStoredData;

		protected abstract IAPProvider Provider { get; }

		protected abstract AppStore AppStore { get; }

		protected abstract bool CanMakePayments { get; }

		public event Action<List<Product>> OnProductsRestored
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnProductsFetched
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<Product> OnDeferredProductArrived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected AbstractIAPPurchasesImplementation(Log logger)
		{
		}

		public InitializationState GetState()
		{
			return InitializationState.Idle;
		}

		protected virtual void ApplyProviderConfiguration()
		{
		}

		public void AttempToFetchIfNeeded(List<IAPPurchase> products)
		{
		}

		public void FetchProducts(List<IAPPurchase> products)
		{
		}

		protected virtual void InitializeUnityIAP()
		{
		}

		private Task ClearDeferredProducts()
		{
			return null;
		}

		protected void ReadDeferredStoredData()
		{
		}

		private void AddDeferredStoredData(string id)
		{
		}

		private void RemoveDeferredStoredData(string id)
		{
		}

		public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
		}

		protected virtual void OnInitializedInternal()
		{
		}

		protected void NotifyProductsFetched()
		{
		}

		public void OnInitializeFailed(InitializationFailureReason error)
		{
		}

		public virtual Product GetProduct(string id)
		{
			return null;
		}

		public virtual bool IsProductAvailableToPurchase(string id)
		{
			return false;
		}

		public Task<IAPPurchaseResult> Purchase(string id)
		{
			return null;
		}

		protected virtual void InitiatePurchase(Product product)
		{
		}

		public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
		{
		}

		protected void OnDeferredPurchase(Product product)
		{
		}

		public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
		{
			return PurchaseProcessingResult.Complete;
		}

		protected abstract bool IsPurchasedProductDeferred(Product product);

		public void Consume(IAPPurchaseResult result)
		{
		}

		protected virtual void Consume(Product product)
		{
		}

		public Task<IAPValidateResponse> Validate(IAPPurchaseResult result)
		{
			return null;
		}

		protected virtual Task<IAPValidateResponse> ExecuteValidation(IAPValidateRequest request)
		{
			return null;
		}

		protected virtual IAPValidateRequest GetValidateRequest(IAPPurchaseResult result)
		{
			return null;
		}

		protected virtual PurchaseProcessingResult ProcessInternal(Product product)
		{
			return PurchaseProcessingResult.Complete;
		}

		public abstract void RestoreProducts();

		public abstract string GetReceipt(Product product);

		protected virtual string GetTransactionId(Product product)
		{
			return null;
		}

		protected void NotifyProductsRestored(bool result)
		{
		}

		protected string Convert(UnityEngine.Purchasing.ProductType type)
		{
			return null;
		}

		protected UnityEngine.Purchasing.ProductType Convert(IAPType type)
		{
			return UnityEngine.Purchasing.ProductType.Consumable;
		}

		protected PurchaseError Convert(PurchaseFailureReason reason)
		{
			return null;
		}

		protected PurchaseError Convert(HttpStatusCode code)
		{
			return null;
		}

		public virtual string ConvertIAPId(string raw)
		{
			return null;
		}

		public bool HasAnyDeferredPurchase()
		{
			return false;
		}

		public Task<IAPPurchaseResult[]> ConsumeDeferredPurchases()
		{
			return null;
		}

		public Task<IAPValidateResponse[]> ValidateDeferredPurchases()
		{
			return null;
		}

		public ProductData GetProductDataByIAPId(string iapId)
		{
			return null;
		}
	}
}
