using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Services;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class AmazonIAPPurchasesImplementation : AbstractIAPPurchasesImplementation
	{
		private IAmazonConfiguration _amazonConfiguration;

		private string _amazonUserId;

		protected override IAPProvider Provider => IAPProvider.none;

		protected override AppStore AppStore => AppStore.NotSpecified;

		protected override bool CanMakePayments => false;

		public AmazonIAPPurchasesImplementation(Log logger)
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

		public override void RestoreProducts()
		{
		}

		protected override Task<IAPValidateResponse> ExecuteValidation(IAPValidateRequest request)
		{
			return null;
		}

		public override string GetReceipt(Product product)
		{
			return null;
		}
	}
}
