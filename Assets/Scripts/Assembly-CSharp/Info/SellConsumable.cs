using System;
using System.Runtime.CompilerServices;

namespace Info
{
	public static class SellConsumable
	{
		private const string ONLINESETTINGS_SELL_CONSUMABLES_DURING_RUN_KEY = "consumables_sell_during_run";

		private const bool ONLINESETTINGS_SELL_CONSUMABLES_DURING_RUN_DEFAULT = true;

		[CompilerGenerated]
		private static Action<UpgradeType, int> m_completed;

		public static bool allowSellConsumablesDuringRun => false;

		public static SellableConsumable activeConsumable { get; set; }

		public static event Action<UpgradeType, int> completed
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

		public static void Sell(SellableConsumable consumable)
		{
		}

		public static void CompleteSelling(UpgradeType upgradeType, int amountPurchased)
		{
		}
	}
}
