using System;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class Achievement : IComparable<Achievement>
	{
		public const int MaximumTiers = 4;

		public AchievementData Definition;

		public int Goal;

		public int Progress;

		public int SingleRunProgress;

		public int CurrentTier;

		public RewardItemData NextReward;

		public int[] TierGoals;

		public int NotifiedTier;

		public float ProgressRatio { get; set; }

		public bool IsTierCompleted => false;

		public bool IsLastTier => false;

		public bool IsAchievementCompleted => false;

		public string NotificationPath => null;

		public int GetCurrentActiveTier()
		{
			return 0;
		}

		public bool HasJustCompletedTier()
		{
			return false;
		}

		public int CompareTo(Achievement other)
		{
			return 0;
		}

		public bool RequiresFacebook()
		{
			return false;
		}

		public bool IsSingleRun()
		{
			return false;
		}

		public bool IsTimeBased()
		{
			return false;
		}

		public bool IsTrophy()
		{
			return false;
		}

		public bool KeepsProgressBetweenTiers()
		{
			return false;
		}

		public bool IsTrackedExactly()
		{
			return false;
		}
	}
}
