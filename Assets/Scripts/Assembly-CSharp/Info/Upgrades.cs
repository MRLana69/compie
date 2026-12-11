using System.Collections.Generic;

namespace Info
{
	public static class Upgrades
	{
		private const int SPAWNRATE_FOR_CHARACTER_LETTERS = 25;

		private const int SPAWNRATE_TO_FORCE_A_SPAWNING = 1500000000;

		private const int SPAWNRATE_FOR_LETTERS = 1500000000;

		private const int SPAWNRATE_FOR_MYSTERYPOWERUP = 23;

		public const int SCORE_BOOSTER_MULTIPLIER_TIER1 = 5;

		public const int SCORE_BOOSTER_MULTIPLIER_TIER2 = 6;

		public const int SCORE_BOOSTER_MULTIPLIER_TIER3 = 7;

		public const int CHARACTER_DAY_MULTIPLIER = 5;

		public const int PLUS_MULTIPLIER_MYSTERY_POWERUP = 10;

		private const float HEADSTART_TIER_ONE_SPEED = 400f;

		private const float HEADSTART_TIER_ONE_LAND_SPEED = 0.01f;

		private const float HEADSTART_TIER_ONE_DURATION = 6f;

		public static readonly HeadstartTier[] HEADSTART_TIERS;

		public static UpgradeType[] consumableUpgradeTypes;

		public static UpgradeType[] specialDealBoxTypes;

		public static UpgradeType[] permanentUpgradeTypes;

		public static readonly Dictionary<UpgradeType, Upgrade> upgrades;

		public static bool IsConsumable(UpgradeType type)
		{
			return false;
		}

		public static bool IsPermanent(UpgradeType type)
		{
			return false;
		}

		public static float GetUpgradeDuration(UpgradeType type)
		{
			return 0f;
		}

		public static float GetNextUpgradeDuration(UpgradeType type)
		{
			return 0f;
		}

		public static int CountUpgradeTiers()
		{
			return 0;
		}

		public static bool IsCompleted(UpgradeType type)
		{
			return false;
		}
	}
}
