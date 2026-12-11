using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyTopRun
	{
		[DataMember]
		public bool HasUnclaimedTopRunReward;

		[DataMember]
		public string CurrentCountry;

		[DataMember]
		public string NextCountry;

		[DataMember]
		public long CurrentScore;
	}
}
