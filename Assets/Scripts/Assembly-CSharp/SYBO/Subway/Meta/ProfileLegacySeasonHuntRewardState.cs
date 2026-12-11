using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacySeasonHuntRewardState
	{
		[DataMember]
		public int TierIndex;

		[DataMember]
		public SeasonRewardStatus MainRewardStatus;
	}
}
