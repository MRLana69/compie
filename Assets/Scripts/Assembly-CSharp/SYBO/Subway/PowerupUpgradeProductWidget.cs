using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class PowerupUpgradeProductWidget : ProductWidget
	{
		[SerializeField]
		private GameObject _upgradeCompletedBanner;

		[SerializeField]
		private PowerupUpgradeLevelWidget[] _levelWidgets;

		private UpgradeSystem _upgradeSystem;

		private string _upgradeId;

		protected override void SetProductItemVisuals(ProductData product)
		{
		}

		public void SetUpgradeData(int currentLevel, int maxLevel)
		{
		}
	}
}
