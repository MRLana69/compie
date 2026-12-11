using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.JsonValidator;
using SYBO.Subway.Meta.Data.PromotionProcessing;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ScheduledPromotionData
	{
		[Required]
		[DataMember]
		public string ID;

		[DataMember]
		[Required]
		public string TimeSlotId;

		[DataMember]
		[IgnoreIfDefault]
		public string PromotionGroupID;

		public TimeSlotData TimeSlot => null;

		public PromotionData PromotionData { get; private set; }

		public bool MatchesId(string id)
		{
			return false;
		}

		public void InitPromotionData(PromotionData promotionData)
		{
		}

		public void ResolveProductSales(IPromotionResolutionStrategy strategy, List<SalesData> activeSales, TimeSlotStatus status)
		{
		}

		public bool InitTimeSlotData(SchedulerData scheduler)
		{
			return false;
		}

		public bool IsPromotingAnyNonConsumables(List<RewardItemData> items)
		{
			return false;
		}
	}
}
