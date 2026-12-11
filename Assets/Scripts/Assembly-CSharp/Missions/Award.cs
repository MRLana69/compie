using System;
using System.Runtime.CompilerServices;
using AppRefresh;

namespace Missions
{
	public abstract class Award
	{
		protected readonly AwardStaticData _awardData;

		private AwardTier _awardActiveTier;

		private DateTime _previewDateTime;

		protected AwardTier _awardProgressTier;

		protected readonly PersistentAwardProgress savedProgress;

		public AwardTierType tierAnimationPlayed;

		private const char SEPERATOR_CHAR = ';';

		[CompilerGenerated]
		private Action<Award> m_onStateChangedHandler;

		public AwardStaticData awardsData => null;

		public AwardGoal[] goals => null;

		public DateTime lastStateChangeDateTime => default;

		public AwardState awardState
		{
			get
			{
				return AwardState.NotSet;
			}
			set
			{
			}
		}

		public bool isNew
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public AwardTierType activeTierType => AwardTierType.None;

		public bool isInPreview { get; set; }

		public int reward => 0;

		private event Action<Award> onStateChangedHandler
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

		protected Award(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
		{
		}

		private void AppWillRefresh(RefreshType refreshType)
		{
		}

		public void Activate()
		{
		}

		private void CheckTierValues()
		{
		}

		public bool BelongsToState(AwardState state)
		{
			return false;
		}

		public int GetProgressAsPercentage()
		{
			return 0;
		}

		protected void CheckAndUpdateProgress()
		{
		}

		private void GoToState(AwardState state)
		{
		}

		private void FlurryLogAwardCollectibleInformation(string throphyDataID, int activeTierTypeID, DateTime dateTime)
		{
		}

		public void RewardPayedOut()
		{
		}

		protected void CalculateNextActiveTier()
		{
		}

		protected void MoveToNextTierOrFinishIfLast()
		{
		}

		public void CompleteCurrentTierIfDebug()
		{
		}

		public bool HasCompletedTierExact(AwardTierType tier)
		{
			return false;
		}

		public void SetBackToInProgress()
		{
		}

		public PersistentAwardProgress GetPersistentProgress()
		{
			return null;
		}

		public void SetAwardTierToAlmostComplete()
		{
		}

		public abstract bool IsGoalAccomplished(AwardGoal goal);

		protected abstract int GetProgressForGoal(AwardGoal goal);

		protected abstract void ActivateCurrentAwardTier();

		protected virtual void DeactivateCurrentAwardTier()
		{
		}

		protected abstract void RecordNewOffsets();
	}
}
