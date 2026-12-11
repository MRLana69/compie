using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Services;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class IAPPurchasesManager
	{
		private const string LegacyDoubleCoinsIAPId = "com.kiloo.subways.doublecoins";

		private const string LegacyDoubleCoinsDiscountIAPId = "com.kiloo.subways.doublecoinsdiscount";

		private const string CurrentDoubleCoinsIAPId = "com.kiloo.subwaysurfers.doublecoins";

		private string[] LegacyNonSupportedIAPIds;

		[CompilerGenerated]
		private Action<RestoreProductsEventData> m_OnProductsRestored;

		[CompilerGenerated]
		private Action m_OnProductsFetched;

		[CompilerGenerated]
		private Action m_OnDeferredPurchaseArrived;

		private AbstractIAPPurchasesImplementation _implementation;

		private Log _logger;

		private List<IAPPurchase> _lastProducts;

		public AbstractIAPPurchasesImplementation Implementation => null;

		public event Action<RestoreProductsEventData> OnProductsRestored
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

		public event Action OnDeferredPurchaseArrived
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

		public void Initialize()
		{
		}

		public InitializationState GetState()
		{
			return InitializationState.Idle;
		}

		public bool IsLoaded()
		{
			return false;
		}

		private void OnInternalProductsFetched()
		{
		}

		private void OnInternalDeferredArrival(Product product)
		{
		}

		private void OnInternalProductsRestored(List<Product> products)
		{
		}

		private void OnNetworkStatusChanged(bool status)
		{
		}

		public Product GetProduct(string id)
		{
			return null;
		}

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void OnDataProcessed()
		{
		}

		private void FetchProducts()
		{
		}

		public List<IAPPurchase> GetIAPPProducts()
		{
			return null;
		}

		public List<IAPPurchase> GetIAPPProducts(string[] ids)
		{
			return null;
		}

		public ProductData GetProductDataByIAPId(string iapId)
		{
			return null;
		}

		public void RestoreProducts()
		{
		}

		public void Consume(IAPPurchaseResult result)
		{
		}

		public string GetReceipt(Product product)
		{
			return null;
		}

		public string ConvertIAPId(string raw)
		{
			return null;
		}

		public Task<IAPPurchaseResult> Purchase(string id)
		{
			return null;
		}

		public bool HasAnyDeferredPurchase()
		{
			return false;
		}

		public Task<IAPValidateResponse> Validate(IAPPurchaseResult result)
		{
			return null;
		}

		public Task<IAPValidateResponse[]> ValidateDeferredPurchases()
		{
			return null;
		}

		public Task<IAPPurchaseResult[]> ConsumeDeferredPurchases()
		{
			return null;
		}
	}
}
