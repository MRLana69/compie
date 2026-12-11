using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class SeasonHuntData
	{
		[DataMember]
		[Required]
		public string TimeSlotId;

		[Required]
		[DataMember]
		public string SeasonTokenId;

		[DataMember]
		public CrewBonusData CrewBonus;

		[DataMember]
		[Required]
		public SeasonPartData[] SeasonParts;

		[Required]
		[DataMember]
		public RepeatingTierData RepeatingTierData;

		[DataMember]
		public string[] UIColors;

		[DataMember]
		public string CurrencyVisualsId;

		private int _numberOfNonRepeatingTiers;

		private List<SeasonHuntRewardData> _rewardsForRegularTiers;

		public TimeSlotData TimeSlot => null;

		public List<SeasonHuntRewardData> RewardsForRegularTiers => null;

		public SeasonPartData GetLastPart()
		{
			return null;
		}

		public int NumberOfNonRepeatingTiers()
		{
			return 0;
		}

		public int GetLastFixedTierRequirement()
		{
			return 0;
		}

		public SeasonHuntRewardData GetRewardDataForTier(int index)
		{
			return null;
		}

		public SeasonHuntRewardData GetRewardDataForRepeatingTier(int index)
		{
			return null;
		}
	}
}
