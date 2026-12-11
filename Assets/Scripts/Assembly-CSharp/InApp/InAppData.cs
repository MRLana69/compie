using System.Collections.Generic;
using Info;
using SYBO.Subway.Info;

namespace InApp
{
	public static class InAppData
	{
		public enum BundleTier
		{
			None = 0,
			BundleTier1 = 1,
			BundleTier2 = 2,
			BundleTier3 = 3,
			BundleTier4 = 4,
			BundleTier5 = 5
		}

		private const string IN_APP_PREFIX_DEFAULT = "com.kiloo.subwaysurfers.";

		private const string IN_APP_CHARACTER_PREFIX = "com.kiloo.subwaycharacter.";

		public const string IN_APP_BOARD_PREFIX = "com.kiloo.subwayboard.";

		private const string IN_APP_PREFIX_IOS = "com.kiloo.subwaysurfers.";

		private const string IN_APP_PREFIX_ANDROID = "com.kiloo.subways.";

		public const string IN_APP_PREFIX = "com.kiloo.subways.";

		private const bool IS_PURE_ANDROID = true;

		private const bool IS_IOS = false;

		private static readonly string[] IN_APP_PREFIXES;

		public const string IN_APP_TIER1 = "com.kiloo.subways.coinstier1";

		public const string IN_APP_TIER2 = "com.kiloo.subways.coinstier2";

		public const string IN_APP_TIER2_5 = "com.kiloo.subways.coinstier2.5";

		public const string IN_APP_TIER3 = "com.kiloo.subways.coinstier3";

		public const string IN_APP_TIER4 = "com.kiloo.subways.coinstier4";

		public const string IN_APP_TIER5 = "com.kiloo.subways.coinstier5";

		public const string IN_APP_TIER6 = "com.kiloo.subways.keystier1";

		public const string IN_APP_TIER6_5 = "com.kiloo.subways.keystier1.5";

		public const string IN_APP_TIER7 = "com.kiloo.subways.keystier2";

		public const string IN_APP_TIER8 = "com.kiloo.subways.keystier3";

		public const string IN_APP_TIER9 = "com.kiloo.subways.keystier4";

		public const string IN_APP_TIER1_DISCOUNT = "com.kiloo.subways.coinstier1discount";

		public const string IN_APP_TIER2_DISCOUNT = "com.kiloo.subways.coinstier2_discount";

		public const string IN_APP_TIER2_5_DISCOUNT = "com.kiloo.subways.coinstier2.5discount";

		public const string IN_APP_TIER3_DISCOUNT = "com.kiloo.subways.coinstier3discount";

		public const string IN_APP_TIER4_DISCOUNT = "com.kiloo.subways.coinstier4discount";

		public const string IN_APP_TIER5_DISCOUNT = "com.kiloo.subways.coinstier5discount";

		public const string IN_APP_TIER6_DISCOUNT = "com.kiloo.subways.keystier1discount";

		public const string IN_APP_TIER6_5_DISCOUNT = "com.kiloo.subways.keystier1.5discount";

		public const string IN_APP_TIER7_DISCOUNT = "com.kiloo.subways.keystier2discount";

		public const string IN_APP_TIER8_DISCOUNT = "com.kiloo.subways.keystier3discount";

		public const string IN_APP_TIER9_DISCOUNT = "com.kiloo.subways.keystier4discount";

		public const string IN_APP_TIER1_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.coinstier1specialdiscount";

		public const string IN_APP_TIER2_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.coinstier2specialdiscount";

		public const string IN_APP_TIER2_5_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.coinstier2.5specialdiscount";

		public const string IN_APP_TIER3_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.coinstier3specialdiscount";

		public const string IN_APP_TIER4_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.coinstier4specialdiscount";

		public const string IN_APP_TIER5_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.coinstier5specialdiscount";

		public const string IN_APP_TIER6_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.keystier1specialdiscount";

		public const string IN_APP_TIER6_5_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.keystier1.5specialdiscount";

		public const string IN_APP_TIER7_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.keystier2specialdiscount";

		public const string IN_APP_TIER8_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.keystier3specialdiscount";

		public const string IN_APP_TIER9_SPECIAL_DISCOUNT = "com.kiloo.subwaysurfers.keystier4specialdiscount";

		public const string IN_APP_DOUBLE_COINS = "com.kiloo.subways.doublecoins";

		public const string IN_APP_DOUBLE_COINS_DISCOUNT = "com.kiloo.subways.doublecoinsdiscount";

		public const string IN_APP_BUNDLE_TIER1 = "com.kiloo.subways.bundletier1";

		public const string IN_APP_BUNDLE_TIER2 = "com.kiloo.subways.bundletier2";

		public const string IN_APP_BUNDLE_TIER3 = "com.kiloo.subways.bundletier3";

		public const string IN_APP_BUNDLE_TIER4 = "com.kiloo.subways.bundletier4";

		public const string IN_APP_BUNDLE_TIER5 = "com.kiloo.subways.bundletier5";

		public const string IN_APP_AD_REMOVAL_TIER1 = "com.kiloo.subways.adremovaltier1";

		public const string IN_APP_AD_REMOVAL_TIER2 = "com.kiloo.subways.adremovaltier2";

		public const string IN_APP_AD_REMOVAL_TIER3 = "com.kiloo.subways.adremovaltier3";

		public const string IN_APP_AD_REMOVAL_TIER4 = "com.kiloo.subways.adremovaltier4";

		public const string IN_APP_CAIRO_BOARD_BUNDLE_TIER1 = "com.kiloo.subwayboard.cairoboard02.bundletier1";

		public const string IN_APP_CAIRO_BOARD_BUNDLE_TIER2 = "com.kiloo.subwayboard.cairoboard02.bundletier2";

		public const string IN_APP_MUMBAI_BOARD_BUNDLE_TIER1 = "com.kiloo.subwayboard.mumbai.bundletier1";

		public const string IN_APP_MUMBAI_BOARD_BUNDLE_TIER2 = "com.kiloo.subwayboard.mumbai.bundletier2";

		public const string IN_APP_CHICK_BOARD_BUNDLE_TIER1 = "com.kiloo.subwayboard.chick.bundletier1";

		public const string IN_APP_CHICK_BOARD_BUNDLE_TIER2 = "com.kiloo.subwayboard.chick.bundletier2";

		public const string IN_APP_WELCOME_PACK_TIER1 = "com.kiloo.subwaysurfers.welcomepacktier01";

		public const string IN_APP_WELCOME_PACK_TIER2 = "com.kiloo.subwaysurfers.welcomepacktier02";

		public const string IN_APP_NEW_YEAR_BOARD_BUNDLE_TIER1 = "com.kiloo.subwayboard.rioboard03.bundletier1";

		public const string IN_APP_NEW_YEAR_BOARD_BUNDLE_TIER2 = "com.kiloo.subwayboard.rioboard03.bundletier2";

		public const string IN_APP_FOURTH_OF_JULY_BOARD_BUNDLE_TIER1 = "com.kiloo.subwayboard.julyboard.bundletier1";

		public const string IN_APP_FOURTH_OF_JULY_BOARD_BUNDLE_TIER2 = "com.kiloo.subwayboard.julyboard.bundletier2";

		public const string IN_APP_DUBAI_TURBO_TEAM_BUNDLE = "com.kiloo.subways.dubaiturboteam.bundle";

		private static readonly string[] IN_APP_CURRENCY_TIERS;

		private static readonly string[] IN_APP_CURRENCY_DISCOUNT_TIERS;

		private static readonly string[] IN_APP_CURRENCY_SPECIAL_DISCOUNT_TIERS;

		private static readonly string[] IN_APP_AD_REMOVAL_TIERS;

		private static readonly string[] IN_APP_LIMITED_BUNDLE_TIERS;

		private static readonly string[] IN_APP_BUNDLE_TIERS;

		private static readonly string[] IN_APP_BOARD_BUNDLE_TIERS;

		private static readonly string[] inAppSpecialBundles;

		private static readonly Dictionary<string, string> IN_APP_TIERS_ONLINE_SETTINGS_IDS;

		private static readonly Dictionary<string, string> IGNORED_IN_APP_TIERS_ONLINE_SETTINGS_IDS;

		public static readonly List<string> LIST_OF_MANAGED_INAPP_IDS;

		public static Dictionary<string, InAppItemModel> inAppData;

		public static int inAppPurchaseCount => 0;

		public static string commaSeparatedProductIds => null;

		static InAppData()
		{
		}

		public static string StripProductPrefixes(string productID)
		{
			return null;
		}

		public static string GetBundleId(BundleTier tier)
		{
			return null;
		}

		public static BundleTier GetBundleTier(string bundleID)
		{
			return BundleTier.None;
		}

		public static string GetInAppOnlineSettingsId(string inAppId)
		{
			return null;
		}

		public static string GetIgnoredInAppOnlineSettingsId(string inAppId)
		{
			return null;
		}

		public static string GetDiscountIdForNormalOffer(string normalOffer)
		{
			return null;
		}

		public static string GetSpecialDiscountIdForNormalOffer(string normalOffer)
		{
			return null;
		}

		public static string[] GetInAppBundleTiers()
		{
			return null;
		}

		public static string[] GetInAppLimitedBundleTiers()
		{
			return null;
		}

		public static string[] GetInAppBoardBundleTiers()
		{
			return null;
		}

		public static string[] GetInAppSpecialBundles()
		{
			return null;
		}

		public static bool InappidIsDynamicLimitedCharacterPurchase(string inappId)
		{
			return false;
		}

		public static bool InappidIsDynamicLimitedBoardPurchase(string inappId)
		{
			return false;
		}

		public static string[] GetCurrencyTiers()
		{
			return null;
		}

		public static string[] GetCurrencyDiscountTiers()
		{
			return null;
		}

		public static string[] GetCurrencySpecialDiscountTiers()
		{
			return null;
		}

		public static string[] GetAdRemovalTiers()
		{
			return null;
		}

		public static string[] GetAllProductIds()
		{
			return null;
		}

		public static bool TryConvertDynamicPurchaseIdToCharacterType(string purchaseId, out Characters.CharacterId charReturned)
		{
			charReturned = default;
			return false;
		}

		public static string ConvertCharacterTypeToDynamicPurchaseId(Characters.CharacterId charId)
		{
			return null;
		}

		private static bool IsUsingCustomIapIdForCharacter(Characters.Model model)
		{
			return false;
		}

		public static IEnumerable<InAppItemModel> GetAllWithItemAndOfferType(InAppItemModel.ItemType itemType, InAppItemModel.OfferType offerType)
		{
			return null;
		}

		public static void PrintDynamicIdsForCharacterTypeForAllPlatforms(Characters.CharacterId characterId)
		{
		}

		public static bool TryConvertDynamicBoardIdToBoardType(string purchaseId, out Boards.BoardId boardReturned)
		{
			boardReturned = default;
			return false;
		}

		public static string ConvertBoardTypeToDynamicPurchaseId(Boards.BoardId boardId)
		{
			return null;
		}

		private static bool IsUsingCustomIapIdForBoard(Boards.Board board)
		{
			return false;
		}

		public static void PrintDynamicIdsForBoardTypeForAllPlatforms(Boards.BoardId boardId)
		{
		}

		public static string OutputAllInapps()
		{
			return null;
		}
	}
}
