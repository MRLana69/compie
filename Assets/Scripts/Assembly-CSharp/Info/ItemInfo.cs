using InApp;
using SYBO.Subway.Info;

namespace Info
{
	public static class ItemInfo
	{
		public const int ItemAmountReceiveDefault = 1;

		private const string ItemTitleIdHoverboard = "hoverboard";

		private const string ItemTitleIdHeadstart = "headstart";

		private const string ItemTitleIdScorebooster = "scorebooster";

		private static readonly string[] SKIP_MISSION_IDS;

		public static string GetItemTitleId(UpgradeType upgradeType)
		{
			return null;
		}

		public static string GetSkipMissionItemTitleId(int missionIndex)
		{
			return null;
		}

		public static string GetItemTitleId(MysteryBox.Type boxType)
		{
			return null;
		}

		public static string GetItemTitleId(IngameShopItems.IngameShopItemType shopItemType)
		{
			return null;
		}

		public static string GetItemTitleId(Characters.CharacterId characterId, Outfit outfit = null)
		{
			return null;
		}

		public static string GetItemTitleId(Boards.BoardId boardId)
		{
			return null;
		}

		public static string GetItemTitleId(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeIdentifier)
		{
			return null;
		}

		public static string GetItemTitleId(Boards.BoardId boardId, HoverboardThemes.HoverboardTheme boardTheme)
		{
			return null;
		}

		public static string GetItemTitleId(InAppItemModel.ItemType itemType)
		{
			return null;
		}

		public static string GetItemTitleId(InAppItemModel.BundleItem bundleItem)
		{
			return null;
		}

		public static bool TryGetItemTitleId(InAppItemModel item, out string itemTitleId)
		{
			itemTitleId = null;
			return false;
		}
	}
}
