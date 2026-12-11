using SYBO.Core.Logging;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class IOSIAPPurchasesImplementation : AbstractIAPPurchasesImplementation
	{
		private IAppleConfiguration _appleConfiguration;

		private IAppleExtensions _appleExtensions;

		private bool _restoreInProgress;

		protected override IAPProvider Provider => IAPProvider.none;

		protected override AppStore AppStore => AppStore.NotSpecified;

		protected override bool CanMakePayments => false;

		public IOSIAPPurchasesImplementation(Log logger)
			: base(null)
		{
		}

		protected override void ApplyProviderConfiguration()
		{
		}

		protected override void OnInitializedInternal()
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

		private void OnRestoredFinalized(bool result)
		{
		}

		public override string GetReceipt(Product product)
		{
			return null;
		}
	}
}
