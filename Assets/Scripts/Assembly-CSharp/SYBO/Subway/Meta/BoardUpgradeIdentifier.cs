using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public struct BoardUpgradeIdentifier : IEquatable<BoardUpgradeIdentifier>, IItemSkinIdentifier
	{
		private static Dictionary<string, BoardUpgradeIdentifier> _cacheData;

		private const char StringSeparator = '.';

		public string Board;

		public string Upgrade;

		public static BoardUpgradeIdentifier None;

		public string ItemId => null;

		public string SkinId => null;

		public string[] Upgrades => null;

		public bool IsDefault => false;

		public BoardUpgradeIdentifier(string board)
		{
			Board = null;
			Upgrade = null;
		}

		public BoardUpgradeIdentifier(string board, string upgrade)
		{
			Board = null;
			Upgrade = null;
		}

		public static BoardUpgradeIdentifier FromIDs(string id, string upgradeId)
		{
			return default;
		}

		public static BoardUpgradeIdentifier FromID(string id)
		{
			return default;
		}

		public override string ToString()
		{
			return null;
		}

		public static string BuildString(string board, string upgrade)
		{
			return null;
		}

		public bool Equals(BoardUpgradeIdentifier other)
		{
			return false;
		}
	}
}
