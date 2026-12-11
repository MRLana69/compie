using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class UserCateredPromotionData : ScheduledPromotionData, IComparable<UserCateredPromotionData>
	{
		[Required]
		[IgnoreIfDefault]
		[DataMember]
		public int OfferFrequency;

		[DataMember]
		[IgnoreIfDefault]
		public int Priority;

		public int CompareTo(UserCateredPromotionData other)
		{
			return 0;
		}
	}
}
