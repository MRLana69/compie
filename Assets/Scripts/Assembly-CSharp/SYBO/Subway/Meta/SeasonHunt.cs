using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway.Meta
{
	public class SeasonHunt : ISeasonHuntProgress, IRewardProgress
	{
		public const string DefaultPrefabId = "hunt_token_default";

		private const string AssetPrefix = "hunt_token_";

		private const string AssetPreview = "_preview";

		private SeasonHuntModel _state;

		private CanvasGroup _canvas;

		public SeasonHuntData Data { get; set; }

		public TimeSlotStatus TimeSlot { get; set; }

		public bool IsExpired { get; set; }

		public int CurrentTierIndex { get; set; }

		public bool CurrentTierRepeating => false;

		public SeasonPartData CurrentPart { get; private set; }

		public List<SeasonHuntTier> Tiers { get; private set; }

		public long AbsoluteProgress => 0L;

		public int CurrentTokens => 0;

		public SeasonHuntTier CurrentTier => null;

		public bool LastTierCompleted => false;

		public int LastUnlockedTierIndex => 0;

		public SeasonHuntTier LastUnlockedTier => null;

		public DateTime CurrentPartEndTime => default;

		public int CurrentPartIndex => 0;

		public bool IsComplete => false;

		public bool ReachedTimeGate => false;

		public int MissingTokens => 0;

		public int NextRewardTarget => 0;

		public int PreviousRewardTarget => 0;

		public int RelativeDisplayTarget => 0;

		public int CurrentDisplayProgress => 0;

		public bool HasUnclaimedReward => false;

		public string TokenId => null;

		public string TokenPreviewId => null;

		public string ID => null;

		public bool HasSavedProgress => false;

		public bool IsStateInitialized => false;

		public SeasonHuntTier NextClaimableTier { get; private set; }

		public int GetIncrementalTokensRequired(SeasonHuntTier tier)
		{
			return 0;
		}

		public bool HasEnoughTokensFor(SeasonHuntTier tier)
		{
			return false;
		}

		public SeasonHuntTier GetTierByIndex(int index)
		{
			return null;
		}

		public SeasonHunt(SeasonHuntModel saveState)
		{
		}

		public bool ShouldReset()
		{
			return false;
		}

		public bool IsCurrentPartExpired(DateTime currentTime)
		{
			return false;
		}

		public SeasonPartData RefreshCurrentPart(DateTime currentTime)
		{
			return null;
		}

		private SeasonPartData GetCurrentPart(DateTime currentTime)
		{
			return null;
		}

		public void Refresh()
		{
		}

		private SeasonHuntTier GetNextClaimableTier()
		{
			return null;
		}

		public void AddRepeatingTier()
		{
		}

		public SeasonHuntTier GetRepeatingTierToDisplay()
		{
			return null;
		}

		public bool TryGetVisualStateForRepeatingTier(int index, out SeasonHuntTierVisualState tierVisualState)
		{
			tierVisualState = default;
			return false;
		}

		public SeasonHuntRewardData GetNextUnlockableRewardData()
		{
			return null;
		}
	}
}
