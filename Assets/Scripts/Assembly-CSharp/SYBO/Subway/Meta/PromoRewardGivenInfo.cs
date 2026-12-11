using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class PromoRewardGivenInfo
	{
		[DataMember]
		public int TimesGiven;

		[DataMember]
		public DateTime RemoveAtTime;
	}
}
