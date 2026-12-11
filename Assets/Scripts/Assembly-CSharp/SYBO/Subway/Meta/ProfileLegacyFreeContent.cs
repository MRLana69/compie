using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyFreeContent
	{
		[DataMember]
		public List<string> SocialMediaRewardsClaimed;

		[DataMember]
		public DateTime LastCollectedFreeLootboxTime;

		[DataMember]
		public int LastWeekFacebookGiftWasCollected;

		[DataMember]
		public bool FreeTokenBoxClaimed;
	}
}
