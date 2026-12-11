using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class EndRunBannerDisplayData : BasePromotionDisplayData
	{
		[IgnoreIfDefault]
		[DataMember]
		[EnumAsString]
		public PromotionEndRunBannerWidgetType SubType;

		public override DisplayInfoType DisplayInfoType => DisplayInfoType.None;
	}
}
