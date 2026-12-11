using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Calendar;

namespace SYBO.Subway.Meta
{
	public class CalendarManager
	{
		[CompilerGenerated]
		private Action m_OnRegularRewardClaimed;

		[CompilerGenerated]
		private Action m_OnMegaRewardClaimed;

		[CompilerGenerated]
		private Action m_OnCalendarUpdate;

		private RewardViewSystem _rewardViewSystem;

		private RewardViewSystem RewardViewSystem => null;

		public event Action OnRegularRewardClaimed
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

		public event Action OnMegaRewardClaimed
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

		public event Action OnCalendarUpdate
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

		public void Initialize()
		{
		}

		private void HandleProfileLoaded(ProfileModel profile)
		{
		}

		private void HandleProfileMerged(ProfileModel profile)
		{
		}

		private void HandleGameData()
		{
		}

		private void ProcessCalendars()
		{
		}

		private void RefreshCalendar()
		{
		}

		private CalendarInstanceData BuildCalendarInstanceFromData(CalendarData data)
		{
			return null;
		}

		private DateTime GetCalendarStartTime(CalendarData data)
		{
			return default;
		}

		private List<CalendarRewardStateData> BuildRegularRewards(CalendarData data, DateTime startTime, DateTime endTime)
		{
			return null;
		}

		private RewardWithFallback GetCalendarRewardFromLootTable(LootTableData lootTableData, int index)
		{
			return null;
		}

		private RewardItemData BuildMegaRewardFromData(MegaReward megaRewardData)
		{
			return null;
		}

		private bool IsCalendarExpired(CalendarInstanceData instanceData, DateTime time)
		{
			return false;
		}

		public void RefreshRewardsState(CalendarInstanceData instanceData)
		{
		}

		private bool RefreshRewardState(CalendarInstanceData instanceData, int dayIndex)
		{
			return false;
		}

		public List<CalendarRewardStateData> GetUnclaimedDailyRewards(string calendarID)
		{
			return null;
		}

		public List<CalendarRewardStateData> GetUnclaimedDailyRewards(CalendarInstanceData instanceData)
		{
			return null;
		}

		public List<CalendarRewardStateData> GetLockedDailyRewards(CalendarInstanceData instanceData)
		{
			return null;
		}

		private List<CalendarRewardStateData> GetDailyRewardsWithState(CalendarInstanceData instanceData, CalendarRewardStatus status)
		{
			return null;
		}

		public bool IsMegaRewardUnclaimed(CalendarInstanceData instanceData)
		{
			return false;
		}

		public bool IsDailyGiftCollected(CalendarInstanceData instanceData)
		{
			return false;
		}

		public List<Currency> GetUnclaimedRewardCost(CalendarInstanceData instanceData, int index)
		{
			return null;
		}

		public void ClaimDailyGift(CalendarInstanceData instanceData, int index, CalendarClaimMethod claimMethod = CalendarClaimMethod.Regular)
		{
		}

		private void HandleLastRewardShown()
		{
		}

		private void HandleMegaRewardShown()
		{
		}

		public void ClaimMegaReward(CalendarInstanceData instanceData)
		{
		}

		private bool IsValid(DateTime dateTime, CalendarData data)
		{
			return false;
		}

		public CalendarInstanceData GetActiveCalendar()
		{
			return null;
		}

		public CalendarInstanceData GetCalendar(string calendarId)
		{
			return null;
		}

		public List<RewardItemData> GetValidRewards(List<RewardWithFallback> rewardWithFallbacks)
		{
			return null;
		}

		public SkinState GetSkinStateFromStatus(CalendarRewardStatus status, bool isDailyGift = false)
		{
			return SkinState.None;
		}

		public SkinState GetMegaRewardSkinStateFromStatus(CalendarRewardStatus status)
		{
			return SkinState.None;
		}

		private void SendAnalyticsEvent(CalendarInstanceData calendar, int index, CalendarClaimMethod claimMethod, List<RewardItemData> rewards, bool isMegaReward)
		{
		}

		public string GetMegaRewardNameLocalized(CalendarInstanceData instanceData)
		{
			return null;
		}

		private int GetDailyGiftIndex(CalendarInstanceData instanceData)
		{
			return 0;
		}

		public int UnclaimedRewardsStreak(CalendarInstanceData instanceData, bool includeDailyGift = true)
		{
			return 0;
		}

		public List<CalendarData> GetFutureCalendars(DateTime time)
		{
			return null;
		}

		public void ClearActivations()
		{
		}
	}
}
