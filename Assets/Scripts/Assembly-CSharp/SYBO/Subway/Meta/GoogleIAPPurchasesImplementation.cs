using SYBO.Core.Logging;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class GoogleIAPPurchasesImplementation : AbstractIAPPurchasesImplementation
	{
		private IGooglePlayConfiguration _configuration;

		private IGooglePlayStoreExtensions _extensions;

		protected override IAPProvider Provider => IAPProvider.none;

		protected override AppStore AppStore => AppStore.NotSpecified;

		protected override bool CanMakePayments => false;

		public GoogleIAPPurchasesImplementation(Log logger)
			: base(null)
		{
		}

		public override string ConvertIAPId(string raw)
		{
			return null;
		}

		protected override void OnInitializedInternal()
		{
		}

		protected override bool IsPurchasedProductDeferred(Product product)
		{
			return false;
		}

		public override void RestoreProducts()
		{
		}

		public override string GetReceipt(Product product)
		{
			return null;
		}
	}
}
