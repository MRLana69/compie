using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class MissionsManager
	{
		[CompilerGenerated]
		private Action m_OnProgressUpdated;

		[CompilerGenerated]
		private Action m_OnActiveMissionSetUpdated;

		[CompilerGenerated]
		private Action<MissionSetData> m_OnMissionSetCompleted;

		[CompilerGenerated]
		private Action m_OnMissionSetClaimable;

		[CompilerGenerated]
		private Action<MissionEntry> m_OnMissionPurchased;

		[CompilerGenerated]
		private Action<MissionEntry> m_OnMissionCompleted;

		[CompilerGenerated]
		private Action<MissionEntry, SharedFeaturePlacementType> m_OnMissionCompletedClaimed;

		private List<MissionEntry> _toCompleteMissions;

		private MissionsModel _missionsModel;

		private Log _logger;

		public RewardItemData CurrentReward => null;

		public int CurrentMissionSetIndex => 0;

		public event Action OnProgressUpdated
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

		public event Action OnActiveMissionSetUpdated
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

		public event Action<MissionSetData> OnMissionSetCompleted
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

		public event Action OnMissionSetClaimable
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

		public event Action<MissionEntry> OnMissionPurchased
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

		public event Action<MissionEntry> OnMissionCompleted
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

		public event Action<MissionEntry, SharedFeaturePlacementType> OnMissionCompletedClaimed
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

		private void OnGameDataProcessed()
		{
		}

		private void OnProfileLoaded(ProfileModel profile)
		{
		}

		private void InitializeMissions()
		{
		}

		private void NotifyIfSetStateUpdated()
		{
		}

		public void SkipMissionSet()
		{
		}

		private void ActivateMissionSet()
		{
		}

		private void RefreshAdsPlacements()
		{
		}

		public bool IsSetCompleted(List<MissionEntry> missions)
		{
			return false;
		}

		public bool IsSetCompletedAndClaimable(List<MissionEntry> missions)
		{
			return false;
		}

		public bool IsActiveSetClaimable()
		{
			return false;
		}

		private bool IsActiveSetCompleted()
		{
			return false;
		}

		public bool IsActiveSetCompletedAndClaimed()
		{
			return false;
		}

		private bool IsCooldownReached(DateTime source, TimeSpan cooldown)
		{
			return false;
		}

		private MissionSetData GetMissionSet(int index)
		{
			return null;
		}

		public Currency GetMissionSkipCost()
		{
			return null;
		}

		public bool IsValidWithAds(int index)
		{
			return false;
		}

		public void SetMissionProgress(MissionEntry mission, int progress)
		{
		}

		private void SetMissionProgressClaimed(MissionEntry mission, int progress)
		{
		}

		public void ClaimMissionProgress(MissionEntry mission)
		{
		}

		public void SetMissionAsCompleted(MissionEntry mission, MissionCompletion completion = MissionCompletion.Objective)
		{
		}

		public void SetMissionAsPurchased(int index)
		{
		}

		public void SetMissionAsCompletedByAds(int index)
		{
		}

		public void CalculateMissionsStateAfterRun()
		{
		}

		public void ClearMissionsBeforeRun()
		{
		}

		public void CalculateMissionsAfterDied(float runTime)
		{
		}

		public void OnTargetReset(MissionTarget target)
		{
		}

		public void OnTargetUpdate(MissionTarget target, int amount, MissionConditionHelper conditionHelper)
		{
		}

		public void OnConditionReset(MissionCondition condition)
		{
		}

		private bool TryClaimProgress(MissionEntry mission, MissionCompletion completion = MissionCompletion.Objective, SharedFeaturePlacementType placementType = SharedFeaturePlacementType.Default)
		{
			return false;
		}

		public bool TryClaimSetProgress(MissionCompletion completion = MissionCompletion.Objective, SharedFeaturePlacementType placementType = SharedFeaturePlacementType.Default)
		{
			return false;
		}

		public bool TryUpdateMissionSet()
		{
			return false;
		}

		public ActiveMissionsSnapshot GetStateSnapshot()
		{
			return null;
		}

		public int UnclaimedCompletedMissions()
		{
			return 0;
		}
	}
}
