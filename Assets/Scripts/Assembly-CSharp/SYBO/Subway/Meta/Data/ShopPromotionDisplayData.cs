using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ShopPromotionDisplayData : BasePromotionDisplayData
	{
		[DataMember]
		[EnumAsString]
		[IgnoreIfDefault]
		public PromotionShopWidgetType SubType;

		[DataMember]
		public string Widget;

		public override DisplayInfoType DisplayInfoType => DisplayInfoType.None;
	}
}
