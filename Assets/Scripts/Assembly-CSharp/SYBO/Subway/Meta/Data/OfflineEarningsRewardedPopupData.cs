using System;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class OfflineEarningsRewardedPopupData : RewardedPopupData
	{
		public int CoinCooldownHours;

		public int CoinsPerCooldown;

		public int MaxEarnings;

		public int Multiplier;

		public int GetCoinsEarned(int hoursSinceLast)
		{
			return 0;
		}
	}
}
