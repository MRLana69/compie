using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class ShopManager
	{
		private readonly string[] SocialMediaRewards;

		private const string SocialMediaFacebook = "facebook";

		private const string SocialMediaTwitter = "twitter";

		private const string SocialMediaYoutube = "youtube";

		private const string SocialMediaInstagram = "instagram";

		private const string SocialMediaTiktok = "tiktok";

		private const string SocialMediaBornThisWay = "bornthisway";

		public const string DoubleCoinsProductId = "coin_doubler";

		public const string FreeTokeBoxProductId = "free_token_box";

		[CompilerGenerated]
		private Action<ProductData> m_PurchaseComplete;

		[CompilerGenerated]
		private Action m_OnAllSocialMediaClaimed;

		private Dictionary<string, string> _productPromotionMapping;

		private IAPPurchaseDataEvent _IAPAnalyticsEvent;

		private Log _logger;

		public List<ScheduledPromotionData> ResolvedPromotions { get; private set; }

		public event Action<ProductData> PurchaseComplete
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

		public event Action OnAllSocialMediaClaimed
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

		private void OnProfileLoaded(ProfileModel obj)
		{
		}

		public void SetNewProductPromotionMapping(Dictionary<string, string> newMapping, List<ScheduledPromotionData> resolvedPromotions)
		{
		}

		public void CleanupResolvedPromotions()
		{
		}

		public bool IsPromotionProduct(string productId)
		{
			return false;
		}

		public bool IsPromotionProduct(string productId, out ScheduledPromotionData promotion)
		{
			promotion = null;
			return false;
		}

		public bool IsPromotionProduct(ProductData productData, out ScheduledPromotionData promotion)
		{
			promotion = null;
			return false;
		}

		public List<ProductData> GetProductsWithItemInGroup(ISkinnableItemData itemData, string groupId, List<ProductData> foundProducts = null)
		{
			return null;
		}

		public List<ProductData> GetProductsWithItemInGroup(ISkinnableItemData itemData, string skinId, string groupId)
		{
			return null;
		}

		public ProductData GetNextValuePackProduct()
		{
			return null;
		}

		public void TryPurchaseProduct(ProductData product, Action<PurchaseEventData> purchaseCallback)
		{
		}

		public void ProcessPurchasedProduct(ProductData product)
		{
		}

		private void ForceSavePurchaseCountForProduct(ScheduledPromotionData promotionData, ProductData productData)
		{
		}

		public void AddOnlyNonConsumableProductsToProfile(ProductData product, RewardOrigin origin)
		{
		}

		public void AddProductToProfile(ProductData product, RewardOrigin origin)
		{
		}

		private PurchaseEventData PurchaseWithCurrency(ProductData product)
		{
			return null;
		}

		private Task<PurchaseEventData> PurchaseWithIAP(ProductData product)
		{
			return null;
		}

		public bool ArePromotionProductsOwned(string promotionId)
		{
			return false;
		}

		public bool ArePromotionProductsOwned(PromotionData promotion)
		{
			return false;
		}

		public List<ScheduledPromotionData> FindPromotionsByGroupId(string promotionGroupId)
		{
			return null;
		}

		public ScheduledPromotionData FindValidPromotionForWidget(ShopWidgetData shopWidgetData)
		{
			return null;
		}

		public PromotionData GetPromotionData(string promotionId)
		{
			return null;
		}

		public ScheduledPromotionData GetScheduledPromotionData(string promotionId)
		{
			return null;
		}

		public bool IsAnyPromotionShopWidgetActive(PromotionShopWidgetType subType)
		{
			return false;
		}

		public bool IsValidPromotion(ScheduledPromotionData data, DisplayInfoType displayType)
		{
			return false;
		}

		public ProductData GetCoinDoublerProduct()
		{
			return null;
		}

		public bool HasNotOwnedItems(ProductData product)
		{
			return false;
		}

		public bool IsProductOwned(ProductData product)
		{
			return false;
		}

		private bool IsConsumableOwned(ProductData product)
		{
			return false;
		}

		private bool IsLimitedConsumable(RewardItemData item)
		{
			return false;
		}

		public bool AreProductItemsInPromotion(ProductData product)
		{
			return false;
		}

		public bool IsProductItemOwned(RewardItemData productItem)
		{
			return false;
		}

		private bool IsCurrencyOwned(CurrencyType currencyType)
		{
			return false;
		}

		public bool AllPromotionsInGroupOwned(string promotionGroupId)
		{
			return false;
		}

		public List<ScheduledPromotionData> GetActivePromotions()
		{
			return null;
		}

		public List<ScheduledPromotionData> GetActivePromotionsForTime(DateTime time)
		{
			return null;
		}

		public ShopPromotionDisplayData GetPromotionDisplayDataBySubtypeForProduct(PromotionShopWidgetType type, string productId, string replacedProductId)
		{
			return null;
		}

		public bool IsPromotionActive(ScheduledPromotionData promotionData)
		{
			return false;
		}

		public ScheduledPromotionData GetActivePromotionByDisplayType(DisplayInfoType displayType)
		{
			return null;
		}

		public void HandleCollectFreeLootBox()
		{
		}

		public void HandleCollectFreeAdLootBox()
		{
		}

		public void SetFreeTokenBoxClaimed(bool value)
		{
		}

		public int GetTimeToNextFreeLootBox()
		{
			return 0;
		}

		public bool CanGetFreeLootBoxFromAds()
		{
			return false;
		}

		public bool IsFreeLootBoxAvailable()
		{
			return false;
		}

		public bool HasCollectedFreeTokenBox()
		{
			return false;
		}

		public bool IsFacebookWeeklyGiftAvailable()
		{
			return false;
		}

		public void CollectWeeklyFacebookGift()
		{
		}

		public void SetSocialMediaRewardClaimed(string id)
		{
		}

		public bool IsSocialMediaRewardClaimed(string id)
		{
			return false;
		}

		public bool AllSocialMediaRewardsClaimed()
		{
			return false;
		}

		public RewardOrigin GetSourceFromSocialMediaLink(string url)
		{
			return RewardOrigin.Default;
		}

		public List<CrewBonusEntryData> BonusEntriesForWidgetData(ShopWidgetData data)
		{
			return null;
		}
	}
}
