using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class UpgradesMetaHelper
	{
		public const string DoubleCoinsUpgradeId = "doubleCoins";

		public const string LowTokenMultiplierUpgradeId = "token_multiplier_low";

		public const string HighTokenMultiplierUpgradeId = "token_multiplier_high";

		public const string ScoreMultiplierUpgradeId = "permanent_score_multiplier";

		private UpgradesList[] UpgradeProductsList => null;

		public List<ProductData> GetProductsForPowerupUpgrade()
		{
			return null;
		}

		public void HandleModifierPurchased(RewardItemData item)
		{
		}

		public static bool IsDoubleCoins(string id)
		{
			return false;
		}

		public static bool IsTokenMultiplier(string id)
		{
			return false;
		}
	}
}
