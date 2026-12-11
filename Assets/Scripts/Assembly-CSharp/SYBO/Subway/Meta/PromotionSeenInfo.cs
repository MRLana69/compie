using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class PromotionSeenInfo
	{
		[DataMember]
		public DateTime NextShowTime;

		[DataMember]
		public DateTime RemoveAtTime;
	}
}
