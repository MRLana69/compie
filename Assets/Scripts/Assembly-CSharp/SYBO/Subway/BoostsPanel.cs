using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoostsPanel : StorePanel
	{
		private const string SingleUseBoostsSectionTextKey = "ui.store.singleUse";

		private const string UpgradeBoostsSectionTextKey = "ui.store.upgrades";

		private const string SingleUseBoostsTooltipTextKey = "ui.store.singleUseBoostTooltip";

		private const string UpgradeBoostsTooltipTextKey = "ui.store.upgradeBoostTooltip";

		[SerializeField]
		private ProductWidget[] _boostWidgets;

		[SerializeField]
		private PowerupUpgradeProductWidget[] _upgradeWidgets;

		[SerializeField]
		private SectionHeaderWidget[] _sectionHeaders;

		private PurchaseFlowController _purchaseFlowController;

		protected override void OnEnable()
		{
		}

		private void PopulateHeaders()
		{
		}

		private void PopulateBoostWidgets()
		{
		}

		private void PopulateUpgradeWidgets()
		{
		}

		private void HandleTryPurchaseProduct(ProductData productData)
		{
		}

		private void HandleOnPurchaseSucceeded()
		{
		}
	}
}
