using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class RewardedPopupModel : ModelBase
	{
		public const string FilePath = "rewarded_popups.json";

		[DataMember]
		public Dictionary<string, TryItemPopupState> TryItemPopupStates;

		[DataMember]
		public int LastTriedPopupIndex;

		[DataMember]
		public DateTime LastTimeOfflineEarningsGiven;

		[DataMember]
		public DateTime LastTryItemReset;

		[DataMember]
		public Dictionary<string, PromoRewardGivenInfo> CrossPromoRewardsGiven;

		public override string Identifier => null;

		public override string FileName => null;

		public void ResetTryPopupStates(DateTime nowTime)
		{
		}

		public void AddTriedItemTo(string popupId, string productId)
		{
		}

		public TryItemPopupState GetOrCreateTryItemState(string id)
		{
			return null;
		}

		public void ResetLastTriedPopupIndex()
		{
		}

		public bool HasTriedItemReadyToBuy(string id, bool iapLoaded)
		{
			return false;
		}

		public void ResetOfflineEarningsDate(DateTime nowTime)
		{
		}

		public PromoRewardGivenInfo GetOrCreatePromoRewardInfo(CrossPromotionPopupEntry entry)
		{
			return null;
		}

		public PromoRewardGivenInfo GetOrCreatePromoRewardInfo(string id)
		{
			return null;
		}

		public void IncrementPromoRewardsGiven(CrossPromotionPopupEntry entry)
		{
		}

		public void IncrementPromoRewardsGiven(string id, DateTime expirationTime)
		{
		}

		public void CleanExistingPromos(DateTime now)
		{
		}
	}
}
