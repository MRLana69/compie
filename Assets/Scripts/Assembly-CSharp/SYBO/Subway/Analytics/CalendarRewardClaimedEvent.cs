using System.Collections.Generic;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Analytics
{
	public class CalendarRewardClaimedEvent : AnalyticsDataEvent
	{
		private const string EventName = "calendar_reward_claimed";

		private const string CalendarId = "calendar_id";

		private const string IsMegaReward = "is_mega_reward";

		private const string EntryIndex = "entry_index";

		private const string ClaimMethod = "claim_method";

		private const string Reward = "reward_{0}";

		private const string RewardAmount = "reward_amount_{0}";

		public CalendarRewardClaimedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string calendarId, int index, CalendarClaimMethod claimMethod, List<RewardItemData> rewards, bool isMegaReward)
		{
			return null;
		}
	}
}
