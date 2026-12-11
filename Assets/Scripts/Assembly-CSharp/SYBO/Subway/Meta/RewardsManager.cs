using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Auth.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	public class RewardsManager
	{
		[CompilerGenerated]
		private Action m_MysteryBoxOpened;

		[CompilerGenerated]
		private Action m_SuperMysteryBoxOpened;

		[CompilerGenerated]
		private Action m_JackpotAquired;

		public const string MiniMysteryBoxId = "mini_mystery_box";

		public const int MiniMysteryBoxPriority = 2;

		public const string MysteryBoxId = "mystery_box";

		public const int MysteryBoxPriority = 1;

		public const string SuperMysteryBoxId = "super_mystery_box";

		public const int SuperMysteryBoxPriority = 0;

		private const int JackpotThreshold = 100000;

		private SyboRandom _random;

		private UpgradesMetaHelper _upgradesHelper;

		[CompilerGenerated]
		private Action m_OnNonConsumableAdded;

		public event Action MysteryBoxOpened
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

		public event Action SuperMysteryBoxOpened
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

		public event Action JackpotAquired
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

		public event Action OnNonConsumableAdded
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

		public long GetProductExpiration(ProductModifier data)
		{
			return 0L;
		}

		public PendingLootboxItem PeekNextLootBoxInQueue()
		{
			return null;
		}

		public virtual void OpenQueuedLootbox(Action<PendingLootboxItem, List<RewardItemData>> onDone)
		{
		}

		protected virtual void OpenLootBox(string lootboxId, Action<List<RewardItemData>> onDone)
		{
		}

		private List<RewardItemData> OpenLootBox(string lootBoxId)
		{
			return null;
		}

		public virtual RewardItemData GetRewardItemFromLootTable(LootTableData lootTable, int lootBoxIndex = -1)
		{
			return null;
		}

		public virtual RewardItemData GetSeededRewardItemFromLootTable(LootTableData lootTable, SyboRandom random, int lootBoxIndex = -1)
		{
			return null;
		}

		protected virtual LootTableEntryData GetRewardFromLootTable(int lootBoxIndex, LootTableData lootTableData, SyboRandom random)
		{
			return null;
		}

		public RewardItemData GetRewardFromEntry(LootTableData lootTableData, LootTableEntryData entry)
		{
			return null;
		}

		public RewardItemData GetSeededRewardFromEntry(LootTableData lootTableData, LootTableEntryData entry, SyboRandom random)
		{
			return null;
		}

		private int GetMultiplier(LootTableData lootTableData, LootTableEntryData entryData)
		{
			return 0;
		}

		public List<string> GetMissingTrophies(LootTableEntryData entry)
		{
			return null;
		}

		public LootTableEntryData GetFallbackRewardFromLootTable(LootTableData lootTableData, SyboRandom random, int fallbackIndex = 0)
		{
			return null;
		}

		public bool IsValid(LootTableEntryData entry)
		{
			return false;
		}

		private string GetRandomCharacterTokenFromWeights(SyboRandom random)
		{
			return null;
		}

		private List<WeightedToken> GetAvailableTokens()
		{
			return null;
		}

		public void AddRewardsToWallet(List<RewardItemData> rewards, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		public void AddRewardToWallet(RewardItemData reward, RewardOrigin origin = RewardOrigin.Default, bool forceQueue = false)
		{
		}

		public bool ContainsNotConsumableReward(List<RewardItemData> rewards)
		{
			return false;
		}

		private bool IsRewardAvailable(RewardItemData rewardItemData)
		{
			return false;
		}

		public RewardItemData GetClaimedReward(RewardWithFallback fallbackReward, out bool wasAvailable)
		{
			wasAvailable = default;
			return null;
		}

		public RewardItemData GetAvailableReward(RewardWithFallback fallbackReward)
		{
			return null;
		}

		public RewardItemData GetAvailableReward(RewardWithFallback fallbackReward, out bool wasAvailable)
		{
			wasAvailable = default;
			return null;
		}

		public RewardItemData GetFallbackRewardFrom(RewardWithFallback fallbackReward)
		{
			return null;
		}

		private RewardItemData CreateFallbackFrom(RewardItemData inputReward, GlobalFallbackReward globalFallback)
		{
			return null;
		}

		private bool CanReceiveCurrency(CurrencyType currencyType)
		{
			return false;
		}

		protected virtual bool ShouldQueueLootboxFrom(RewardOrigin origin)
		{
			return false;
		}

		public void AddPurchasedPowerup(List<RewardItemData> rewards, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		public void AddPurchasedUpgrade(ProductData product)
		{
		}

		public void AddReward(RewardItemData reward, RewardOrigin origin)
		{
		}

		public void AddPurchasedUpgrade(RewardItemData reward)
		{
		}

		public virtual List<ProductData> GetPurchasablePowerupUpgrades()
		{
			return null;
		}

		public bool HasTokensToReceive(CurrencyType tokenAsCurrency)
		{
			return false;
		}

		private bool HasTokensToReceive(string tokenId)
		{
			return false;
		}

		private void UpdateLootboxAchievements(string lootboxId, List<RewardItemData> rewards)
		{
		}

		public long GetCurrencyExpiration(CurrencyType type)
		{
			return 0L;
		}

		public void GiveSocialProviderRewards(AuthProvider provider)
		{
		}

		public List<RewardItemData> MergeAllRewards(List<RewardItemData> rewards)
		{
			return null;
		}

		public List<RewardItemData> GetClaimableRewardsForTier(RewardTierData tier, int groupId = -1)
		{
			return null;
		}

		public string GetLocalizedRewardName(RewardItemData reward)
		{
			return null;
		}
	}
}
