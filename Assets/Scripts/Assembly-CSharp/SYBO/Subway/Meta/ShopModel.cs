using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ShopModel : ModelBase
	{
		public const string FilePath = "free_content.json";

		[DataMember]
		public Dictionary<string, ResolvedPromotionInstance> ResolvedPromotions;

		[DataMember]
		public List<string> SocialMediaRewardsClaimed;

		[DataMember]
		public DateTime LastCollectedFreeLootboxTime;

		[DataMember]
		public int AdLootBoxesClaimedCount;

		[DataMember]
		public int LastWeekFacebookGiftWasCollected;

		[DataMember]
		public bool FreeTokenBoxClaimed;

		public override string Identifier => null;

		public override string FileName => null;

		public void SetFreeTokenClaimed()
		{
		}

		public void SetLastWeekFacebookGiftWasCollected(int occurrence)
		{
		}

		public void UpdateLastCollectedFreeLootboxTime(DateTime time)
		{
		}

		public void CollectAdLootBox()
		{
		}

		public void AddSocialMediaRewardsClaimed(string id)
		{
		}

		public ResolvedPromotionInstance GetResolvedPromotion(string promotionId)
		{
			return null;
		}

		public DateTime GetResolvedPromotionTime(string timeslotId)
		{
			return default;
		}

		public void SaveResolvedPromotion(ScheduledPromotionData promotionData, DateTime resolutionTime)
		{
		}

		public void AddProductToResolvedPromotion(ScheduledPromotionData promotionData, ProductData productData)
		{
		}

		public void DeleteResolvedPromotions(List<string> promotionsToRemove)
		{
		}

		public bool IncrementPurchaseCount(ScheduledPromotionData promotionData, ProductData productData)
		{
			return false;
		}

		public int GetPurchaseCount(string promotionID, ProductData productData)
		{
			return 0;
		}
	}
}
