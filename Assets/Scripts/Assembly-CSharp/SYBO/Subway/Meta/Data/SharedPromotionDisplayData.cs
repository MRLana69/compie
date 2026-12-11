using System;
using System.Runtime.Serialization;
using SYBO.Common;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	[DataContract]
	public class SharedPromotionDisplayData
	{
		[IgnoreIfDefault]
		[DataMember]
		public string HeadlineTextKey;

		[IgnoreIfDefault]
		[DataMember]
		public string DescriptionTextKey;

		[IgnoreIfDefault]
		[DataMember]
		public string AddedValueTextKey;

		[DataMember]
		[IgnoreIfDefault]
		public string AdditionalTextKey;

		[DataMember]
		[IgnoreIfDefault]
		public string LastCallNotificationKey;

		[DataMember]
		[IgnoreIfDefault]
		public string ColorSchema;

		public SharedPromotionDisplayData Clone()
		{
			return null;
		}

		public void ApplyOverride(SharedPromotionDisplayData overrider)
		{
		}
	}
}
