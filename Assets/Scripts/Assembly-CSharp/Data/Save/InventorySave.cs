using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using InApp;
using Info;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;

namespace Data.Save
{
	public class InventorySave : DataManager<InventorySave>
	{
		[CompilerGenerated]
		private static Action m_coinsChanged;

		[CompilerGenerated]
		private static Action m_keysChanged;

		[CompilerGenerated]
		private static Action<UpgradeType, int> m_powerupsChanged;

		public static int keys
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public static int coins
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public static int unrewardedCoins
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static List<CelebrationReward> pendingRewards => null;

		public static Dictionary<Boards.BoardId, Dictionary<HoverboardThemes.ThemeIdentifier, BoardThemeData>> boardThemeData => null;

		public static CelebrationReward lastAddedReward { get; private set; }

		public static Dictionary<Characters.CharacterId, int> selectedOutfits => null;

		public static Dictionary<Characters.CharacterId, List<int>> unlockedOutfits => null;

		public static List<Characters.CharacterId> unlockedCharacters => null;

		public static Dictionary<Characters.CharacterId, int> collectedCharacterTokens => null;

		public static List<Boards.BoardId> unlockedBoards => null;

		public static Dictionary<UpgradeType, int> upgrades => null;

		public static event Action coinsChanged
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

		public static event Action keysChanged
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

		public static event Action<UpgradeType, int> powerupsChanged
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

		public static void SetKeys(int newAmount)
		{
		}

		public static void SetCoins(int newAmount)
		{
		}

		public static void IncreaseCoins(int amount, string sourceId)
		{
		}

		public static void DecreaseCoins(int amount, string itemId, string secondaryItemId = "N/A")
		{
		}

		public static void IncreaseKeys(int amount, string sourceId)
		{
		}

		public static void DecreaseKeys(int amount, string itemId, string secondaryItemId = "N/A")
		{
		}

		private static void LogEarnedEvent(int amount, InAppItemModel.ItemType itemType, string sourceId)
		{
		}

		private static void LogSpentEvent(int amount, InAppItemModel.ItemType itemType, string itemId, string secondaryItemId)
		{
		}

		public static void RewardUnrewardedCoins()
		{
		}

		public static void Use(UpgradeType type)
		{
		}

		public static int GetAmount(UpgradeType type)
		{
			return 0;
		}

		public static int GetTier(UpgradeType type)
		{
			return 0;
		}

		public static void IncreaseAmount(UpgradeType type, int amount)
		{
		}

		public static void IncreaseTier(UpgradeType type)
		{
		}

		public static void ResetTier(UpgradeType type)
		{
		}

		public static void AddPendingReward(CelebrationReward reward, Func<CelebrationRewardOrigin, int> getRewardPriority)
		{
		}

		public static void RemovePendingReward(CelebrationReward rewardToRemove)
		{
		}

		public static int GetOutfitCount()
		{
			return 0;
		}
	}
}
