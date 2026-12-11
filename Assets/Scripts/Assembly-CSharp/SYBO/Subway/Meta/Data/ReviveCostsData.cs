using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ReviveCostsData
	{
		[DataMember]
		[Required]
		public float ReviveTime;

		[Required]
		[DataMember]
		public float MinTimeToDismiss;

		[Required]
		[DataMember]
		public int BaseKeyCost;

		[Required]
		[DataMember]
		public int KeyCostMultiplier;

		[Required]
		[DataMember]
		public int KeyCostCap;

		[Required]
		[DataMember]
		public int ReviveWithAdsPerRunCap;

		[DataMember]
		[Required]
		public int ReviveWithBonusPerRunCap;

		[Required]
		[DataMember]
		public int FirstAllowedRunForAdsRevive;

		[Required]
		[DataMember]
		public int FirstAllowedRunForKeysRevive;

		[DataMember]
		public int ReviveWithMultipleAdsPerRunCapMain;

		[DataMember]
		public bool ReviveWithMultipleAdsEnabled;

		[DataMember]
		public int ReviveWithMultipleAdsDailyCap;

		[DataMember]
		public int ShortRunTimeSec;

		[DataMember]
		public int ShortRunBaseKeyCost;

		[EnumAsString]
		[DataMember]
		public GrowthModel KeyCostGrowthModel;

		[DataMember]
		public int KeyCostInflation;

		[DataMember]
		public bool IncreaseKeyCostWhenAdReviving;
	}
}
