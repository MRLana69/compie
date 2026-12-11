using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacySeasonHunt
	{
		[DataMember]
		public int TokensPickedUpThisSeason;

		[DataMember]
		public string ThisSeasonTimeSlotId;

		[DataMember]
		public List<SeasonHuntRewardStateV1> RewardsThisSeason;

		[DataMember]
		public bool ShownNewSeasonPopup;
	}
}
