using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class BoardsManager
	{
		public const string BoardsProductGroupId = "boards";

		[CompilerGenerated]
		private Action<AvailableBoard> m_OnSelectedBoardChanged;

		[CompilerGenerated]
		private Action<AvailableBoard> m_OnBoardUpgradeStateChanged;

		[CompilerGenerated]
		private Action<BoardUpgradeIdentifier, RewardOrigin> m_OnBoardAdded;

		[CompilerGenerated]
		private Action<BoardUpgradeIdentifier, RewardOrigin> m_OnBoardUpgradeAdded;

		[CompilerGenerated]
		private Action m_OnAvailableBoardsRefreshed;

		private List<ProductData> _productsHelper;

		private List<AvailableBoard> _availableBoards;

		private bool _refreshNeeded;

		private SyboRandom _random;

		private Log _logger;

		public string SelectedBoard => null;

		public OwnedBoardEntry SelectedBoardState => null;

		public event Action<AvailableBoard> OnSelectedBoardChanged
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

		public event Action<AvailableBoard> OnBoardUpgradeStateChanged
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

		public event Action<BoardUpgradeIdentifier, RewardOrigin> OnBoardAdded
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

		public event Action<BoardUpgradeIdentifier, RewardOrigin> OnBoardUpgradeAdded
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

		public event Action OnAvailableBoardsRefreshed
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

		private void HandleAchievementsUpdated()
		{
		}

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void InitializeBoards()
		{
		}

		private void OnDataProcessed()
		{
		}

		private void HandleOnSeasonHuntRefreshed()
		{
		}

		protected virtual void InitializeAvailableBoards()
		{
		}

		public void SetRefreshNeeded()
		{
		}

		public void ForceRefreshAvailableBoards()
		{
		}

		public void ForceRebuildAvailableBoards()
		{
		}

		public void TryRefreshBoards()
		{
		}

		public List<AvailableBoard> GetAvailableBoards()
		{
			return null;
		}

		public AvailableBoard GetBoard(string id)
		{
			return null;
		}

		public BoardVariationData GetBoardVariationData(BoardUpgradeIdentifier identifier)
		{
			return null;
		}

		public BoardUpgradeIdentifier GetFirstAvailableBoardIdentifier(string[] boards)
		{
			return default;
		}

		public AvailableBoard GetSelectedBoard()
		{
			return null;
		}

		public bool IsSelectedBoard(string boardId)
		{
			return false;
		}

		public AvailableBoard GetRandomOwnedBoard()
		{
			return null;
		}

		public void SelectBoard(string boardId)
		{
		}

		public virtual void TurnOnUpgrade(BoardUpgradeIdentifier boardUpgradeId)
		{
		}

		public virtual void TurnOffUpgrade(BoardUpgradeIdentifier boardUpgradeId)
		{
		}

		private void SetUpgradeState(BoardUpgradeIdentifier identifier, bool isEquiped)
		{
		}

		public void RemoveBoardUpgradeNotification(BoardUpgradeIdentifier boardUpgradeId, UINotificationType type)
		{
		}

		public bool IsAvailable(string boardId)
		{
			return false;
		}

		public bool IsAvailable(string boardId, string upgrade)
		{
			return false;
		}

		private bool IsBoardAvailableForPurchase(BoardData boardData, out ItemAvailability availability)
		{
			availability = default;
			return false;
		}

		public bool IsOwned(string id)
		{
			return false;
		}

		public bool IsOwned(BoardUpgradeIdentifier boardUpgradeId)
		{
			return false;
		}

		public bool IsSeasonHuntRewardBoard(string boardId)
		{
			return false;
		}

		public bool IsSeasonHuntRewardBoard(string boardId, string upgradeId)
		{
			return false;
		}

		public void AddBoardOrUpgrade(BoardUpgradeIdentifier identifier, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void InsertBoardByPriority(AvailableBoard board)
		{
		}

		private int SortByPriority(AvailableBoard x, AvailableBoard y)
		{
			return 0;
		}

		private bool ShouldAutoSelectWhenAdded(RewardOrigin origin)
		{
			return false;
		}

		public string[] GetBoardActiveUpgrades(string id)
		{
			return null;
		}

		protected virtual void RefreshAchievements()
		{
		}
	}
}
