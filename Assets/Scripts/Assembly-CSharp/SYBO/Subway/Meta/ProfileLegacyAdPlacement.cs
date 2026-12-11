using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyAdPlacement
	{
		[DataMember]
		public DateTime DailyCountDate;

		[DataMember]
		public int DailyCount;
	}
}
