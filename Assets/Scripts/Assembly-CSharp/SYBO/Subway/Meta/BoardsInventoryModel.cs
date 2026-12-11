using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class BoardsInventoryModel : ModelBase
	{
		private readonly List<string> EXPIRE_BOARD_HELPER;

		private readonly List<string> EXPIRE_UPGRADE_HELPER;

		public const string FilePath = "boards_inventory.json";

		[DataMember]
		public string SelectedBoard;

		[DataMember]
		public string LastPermanentSelectedBoard;

		[DataMember]
		public Dictionary<string, ExpirableValue<OwnedBoardEntry>> OwnedBoards;

		public override string Identifier => null;

		public override string FileName => null;

		public OwnedBoardEntry GetOwnedBoard(string boardId)
		{
			return null;
		}

		public void SetSelectedBoard(string board)
		{
		}

		private bool IsTemporaryOwnership(string board)
		{
			return false;
		}

		public bool HasBoardUpgrade(BoardUpgradeIdentifier boardUpgradeIdentifier)
		{
			return false;
		}

		public void SetUpgradeState(string upgradedBoard, string boardUpgrade, bool value)
		{
		}

		public OwnedBoardEntry AddBoard(string upgradedBoard, string boardUpgrade)
		{
			return null;
		}

		public int NumberOfOwnedBoardUpgrades()
		{
			return 0;
		}

		public int NumberOfOwnedBoards()
		{
			return 0;
		}

		public void ConsumeBoardUsage()
		{
		}

		public void CheckExpired(long clientUnixTime)
		{
		}

		private bool CheckExpiredBoardUpgrades(long clientUnixTime, Dictionary<string, ExpirableValue<bool>> upgrades)
		{
			return false;
		}

		public bool OwnsSelectedBoard()
		{
			return false;
		}
	}
}
