using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class WalletModelMigratorV1 : ModelMigrator<WalletModelV1, WalletModel>
	{
		private const string LegacyIOSDoubleCoins = "chili_coin_doubler_ios";

		private const string LegacyAndroidDoubleCoins = "chili_coin_doubler_android";

		private const string LatestDoubleCoins = "coin_doubler";

		protected override WalletModel MigrateInner(WalletModelV1 other)
		{
			return null;
		}

		public static void MigrateCurrencies(Dictionary<CurrencyType, int> source, Dictionary<CurrencyType, ExpirableValue<int>> target)
		{
		}

		public static void MigrateCoinDoubler(List<string> ownedProducts)
		{
		}
	}
}
