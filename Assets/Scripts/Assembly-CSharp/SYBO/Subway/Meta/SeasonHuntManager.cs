using System;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class SeasonHuntManager : ISeasonHuntManager
	{
		[CompilerGenerated]
		private Action<SeasonHuntTier> m_OnSeasonHuntRewardClaimed;

		[CompilerGenerated]
		private Action<SeasonHuntTier> m_OnSeasonHuntRewardUnlocked;

		[CompilerGenerated]
		private Action<SeasonHuntTier> m_OnSeasonHuntRewardNonPurchasedUnlocked;

		[CompilerGenerated]
		private Action<SeasonHuntTier, Currency> m_OnCurrentTierSkipped;

		[CompilerGenerated]
		private Action m_OnSeasonHuntRefreshed;

		private Log _logger;

		private bool _shouldSpawnTokens;

		public SeasonHunt CurrentSeasonHunt { get; set; }

		public SeasonHuntProgressSnapshot LastSeasonHuntProgressSnapshot { get; private set; }

		public RewardItemData[] NewSeasonHuntRewards { get; private set; }

		public bool ShouldShowNewSeasonHuntPopup => false;

		public bool ShouldSpawnToken => false;

		public event Action<SeasonHuntTier> OnSeasonHuntRewardClaimed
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

		public event Action<SeasonHuntTier> OnSeasonHuntRewardUnlocked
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

		public event Action<SeasonHuntTier> OnSeasonHuntRewardNonPurchasedUnlocked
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

		public event Action<SeasonHuntTier, Currency> OnCurrentTierSkipped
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

		public event Action OnSeasonHuntRefreshed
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

		public string GetSeasonIdIfExists()
		{
			return null;
		}

		public void Initialize()
		{
		}

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void OnGameDataProcessed()
		{
		}

		private void ForceRefresh()
		{
		}

		public void Refresh()
		{
		}

		public void SeasonTokenPickedUp()
		{
		}

		private void AddRepeatingTiersIfNeeded(bool isPurchase = false, bool unlockRewards = true)
		{
		}

		public void AddSeasonTokens(int tokenCount, bool isPurchase = false)
		{
		}

		private bool ShouldSpawnTokens()
		{
			return false;
		}

		public bool AllowLootTableSeasonTokens()
		{
			return false;
		}

		private void TryToUnlockRewards(bool isPurchase = false)
		{
		}

		private void UnlockNextReward(SeasonHuntRewardData nextSeasonHuntReward, bool isPurchase)
		{
		}

		public RewardItemData[] GetDisplayedTierRewards(int tierIndex)
		{
			return null;
		}

		protected virtual RewardItemData[] GetActualSeasonHuntRewards(SeasonHuntRewardData seasonHuntRewardData, out bool[] isFallback)
		{
			isFallback = null;
			return null;
		}

		protected virtual void ClaimPastUnclaimedRewards(bool skipConsumables = false)
		{
		}

		public RewardItemData[] ClaimTierRewards(SeasonHuntTier tier, bool skipConsumables = false)
		{
			return null;
		}

		private RewardItemData[] ClaimSeasonRewards(int tierIndex, SeasonHuntRewardData rewardData, bool skipConsumables)
		{
			return null;
		}

		private RewardItemData ClaimSeasonReward(int tierIndex, RewardItemData reward, bool skipConsumables, bool isFallback)
		{
			return null;
		}

		private SeasonHuntRewardData GetNextUnlockableRewardData()
		{
			return null;
		}

		public bool IsRewardTimeGated(SeasonHuntRewardData data)
		{
			return false;
		}

		public Currency GetSkipTierPrice()
		{
			return null;
		}

		public void SkipCurrentTier(Action<PurchaseEventData> purchaseCallback)
		{
		}

		private PurchaseEventData SkipTier(SeasonHuntTier tier, Currency price)
		{
			return null;
		}

		private bool RefreshCurrentSeasonPart()
		{
			return false;
		}

		public void InitializeIfNotSet(bool notify = true)
		{
		}

		private void InitializeSeasonHunt(bool notify = true)
		{
		}

		private void UpdateActiveSeasonData()
		{
		}

		public bool IsWithinActiveSeason()
		{
			return false;
		}

		private void SetNewActiveSeason()
		{
		}

		private void SetSeason()
		{
		}

		public SeasonHuntData GetLastActiveSeasonHunt()
		{
			return null;
		}

		public SeasonHuntData GetPastSeasonData(string timeSlotId)
		{
			return null;
		}

		public void NewSeasonHuntPopupShown()
		{
		}

		public int GetLastUnlockedSeasonTierSeen()
		{
			return 0;
		}

		public void MarkUnlockedSeasonTierAsSeen(int tierIndex)
		{
		}

		public bool IsNextRewardTimeGated(SeasonHuntTier tier = null)
		{
			return false;
		}

		public RewardItemData FindSeasonHuntItemReward(IItemSkinIdentifier identifier)
		{
			return null;
		}

		public RewardItemData FindSeasonHuntCharacterReward(CharacterOutfitIdentifier characterOutfit)
		{
			return null;
		}

		public RewardItemData FindSeasonHuntBoardReward(BoardUpgradeIdentifier boardUpgrade)
		{
			return null;
		}

		public void TakeProgressSnapshot()
		{
		}

		public void ExchangeEventCoins()
		{
		}

		public long GetEventCoinsExpirationValue()
		{
			return 0L;
		}
	}
}
