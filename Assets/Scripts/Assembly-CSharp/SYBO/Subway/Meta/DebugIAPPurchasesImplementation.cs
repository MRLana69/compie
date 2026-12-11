using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Services;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class DebugIAPPurchasesImplementation : AbstractIAPPurchasesImplementation
	{
		private Dictionary<string, Product> _debugProducts;

		protected override IAPProvider Provider => IAPProvider.none;

		protected override AppStore AppStore => AppStore.NotSpecified;

		protected override bool CanMakePayments => false;

		public DebugIAPPurchasesImplementation(Log logger)
			: base(null)
		{
		}

		public void Debug_FailedInitialization()
		{
		}

		public void Debug_Initialization()
		{
		}

		public override Product GetProduct(string id)
		{
			return null;
		}

		public override bool IsProductAvailableToPurchase(string id)
		{
			return false;
		}

		private Product GetProductInstance(string id, ProductType type)
		{
			return null;
		}

		protected override Task<IAPValidateResponse> ExecuteValidation(IAPValidateRequest request)
		{
			return null;
		}

		public override string ConvertIAPId(string raw)
		{
			return null;
		}

		protected override void InitializeUnityIAP()
		{
		}

		protected override void InitiatePurchase(Product product)
		{
		}

		protected override bool IsPurchasedProductDeferred(Product product)
		{
			return false;
		}

		protected override PurchaseProcessingResult ProcessInternal(Product product)
		{
			return PurchaseProcessingResult.Complete;
		}

		public override void RestoreProducts()
		{
		}

		protected override void Consume(Product product)
		{
		}

		public override string GetReceipt(Product product)
		{
			return null;
		}

		protected override string GetTransactionId(Product product)
		{
			return null;
		}
	}
}
