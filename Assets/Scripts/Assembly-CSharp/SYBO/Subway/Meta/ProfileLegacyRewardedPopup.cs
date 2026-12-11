using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyRewardedPopup
	{
		[DataMember]
		public bool IsSystemActive;

		[DataMember]
		public Dictionary<string, int> PopupsShownLifetime;

		[DataMember]
		public Dictionary<string, int> PopupsShownToday;

		[DataMember]
		public int TotalPopupsShownToday;

		[DataMember]
		public DateTime LastCapReset;

		[DataMember]
		public DateTime LastTimeShown;

		[DataMember]
		public DateTime LastTimeOfflineEarningsGiven;
	}
}
