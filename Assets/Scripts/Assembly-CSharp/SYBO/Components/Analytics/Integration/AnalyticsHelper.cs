using System.Collections.Generic;
using InApp;
using Info;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;

namespace SYBO.Components.Analytics.Integration
{
	public class AnalyticsHelper
	{
		private static Dictionary<string, string> AndroidOsVersionByApiVersion;

		private static List<KeyValuePair<string, string>> AndroidApiVersionByOsVersion;

		public static float GetLocalCurrencyPriceAsFloat(string localPriceWithCurrency, InAppItemModel.ItemType itemType, string itemTitleId)
		{
			return 0f;
		}

		private static bool ContainsDigits(string text)
		{
			return false;
		}

		public static InAppItemModel.ItemType ConvertFacebookRewardToItemType(FacebookRewardsInfo.FacebookRewardType rewardType)
		{
			return InAppItemModel.ItemType.Undefined;
		}

		public static bool ShouldTrackRewardPayout(CelebrationReward reward)
		{
			return false;
		}

		public static void ConvertRewardToItemAddedParameters(CelebrationReward reward, out ObtainableItemSource itemSource, out long sourceId, out string sourceMeta, out string itemTitleId, out InAppItemModel.ItemType itemType, out long itemBalanceAfter, out long itemDelta)
		{
			itemSource = default;
			sourceId = default;
			sourceMeta = null;
			itemTitleId = null;
			itemType = default;
			itemBalanceAfter = default;
			itemDelta = default;
		}

		public static InAppItemModel.ItemType ItemTypeForIngameShopItemType(IngameShopItems.IngameShopItemType shopItemType)
		{
			return InAppItemModel.ItemType.Undefined;
		}

		private static bool IsVideoReward(CelebrationReward reward)
		{
			return false;
		}

		public static int GetItemBalanceForIngameShopItem(IngameShopItems.IngameShopItemType shopItemType)
		{
			return 0;
		}

		public static int GetItemBalance(InAppItemModel.ItemType itemType, Characters.CharacterId characterId = Characters.CharacterId.fresh)
		{
			return 0;
		}

		public static int GetItemPayoutAmount(InAppItemModel item)
		{
			return 0;
		}

		public static string GetSyboAnalyticsMissionSetString()
		{
			return null;
		}

		public static string GetAndroidDeviceOsString(string deviceOs)
		{
			return null;
		}

		private static string GetAndroidDeviceOsString(string osVersion, string apiVersion)
		{
			return null;
		}

		private static string GetAndroidOsVersionFromApiVersion(string apiVersion)
		{
			return null;
		}

		private static string ValidateAndroidOsVersionFromApiVersion(string osVersion, string apiVersion)
		{
			return null;
		}
	}
}
