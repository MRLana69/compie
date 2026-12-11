using System;
using System.Runtime.Serialization;
using SYBO.Common;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public abstract class BasePromotionDisplayData
	{
		[DataMember]
		public string CallToActionType;

		[DataMember]
		[IgnoreIfDefault]
		public string BackgroundImageId;

		[DataMember]
		[IgnoreIfDefault]
		public string IconId;

		[DataMember]
		[IgnoreIfDefault]
		public SharedPromotionDisplayData Overrider;

		public SharedPromotionDisplayData SharedDisplayData { get; set; }

		public abstract DisplayInfoType DisplayInfoType { get; }

		public CallToActionType GetCallActionType()
		{
			return SYBO.Subway.Meta.Data.CallToActionType.OpenPopup;
		}
	}
}
