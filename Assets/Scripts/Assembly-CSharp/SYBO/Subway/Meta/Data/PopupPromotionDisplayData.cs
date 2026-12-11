using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class PopupPromotionDisplayData : BasePromotionDisplayData
	{
		[DataMember]
		[IgnoreIfDefault]
		public int MainScreenCooldownSeconds;

		[DataMember]
		[IgnoreIfDefault]
		public string BannerType;

		[IgnoreIfDefault]
		[EnumAsString]
		[DataMember]
		public PromotionPopupType SubType;

		public override DisplayInfoType DisplayInfoType => DisplayInfoType.None;
	}
}
