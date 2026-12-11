using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using UI.Screens.RewardManagement;

public static class RewardManager
{
	private const int UnusedInt = -1;

	public static bool canShowMultipleQueuedCelebrations;

	private static long _nextRewardUid;

	private static readonly Dictionary<CelebrationRewardOrigin, int> PENDING_REWARD_PRIORITY;

	[CompilerGenerated]
	private static Action<CelebrationReward> m_OnMysteryBoxAddedForUnlock;

	[CompilerGenerated]
	private static Action<CelebrationReward> m_OnRewardPaidOut;

	public static int rewardsToUnlockCount => 0;

	public static event Action<CelebrationReward> OnMysteryBoxAddedForUnlock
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

	public static event Action<CelebrationReward> OnRewardPaidOut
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

	public static void AddRewardToUnlock(CelebrationRewardOrigin origin, ObtainableItemSource syboAnalyticsSource, string kilooAnalyticsSourceId = null, string syboAnalyticsSourceMeta = null)
	{
	}

	public static void AddRewardToUnlock(CelebrationReward reward)
	{
	}

	public static long GenerateRewardUid()
	{
		return 0L;
	}

	private static void AddMysteryBoxToUnlock(CelebrationReward reward)
	{
	}

	public static CelebrationReward[] GetRewardsToUnlockForCelebration()
	{
		return null;
	}

	public static void RewardPaidOut(CelebrationReward celebrationReward)
	{
	}

	public static List<CelebrationReward> GetWeeklyHuntRewardsToUnlock()
	{
		return null;
	}

	public static void PayoutNonMysteryBoxRewards()
	{
	}

	private static bool IsRewardMysteryBox(CelebrationReward reward)
	{
		return false;
	}

	public static void SetNextRewardUid(long rewardUid)
	{
	}

	public static MysteryBox.Type ConvertRewardOriginToBoxType(CelebrationRewardOrigin origin)
	{
		return MysteryBox.Type.Normal;
	}

	private static int GetPendingRewardPriority(CelebrationRewardOrigin origin)
	{
		return 0;
	}
}
