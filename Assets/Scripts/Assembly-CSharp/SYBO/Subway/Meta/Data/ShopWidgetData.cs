using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ShopWidgetData
	{
		[Required]
		[DataMember]
		public string Widget;

		[DataMember]
		public string Text;

		[DataMember]
		public string Description;

		[DataMember]
		public bool ShowDescription;

		[DataMember]
		public string Tooltip;

		[DataMember]
		public string Url;

		[DataMember]
		public string ProductId;

		private ProductData _overrideProduct;

		[DataMember]
		public string Promotion;

		[DataMember]
		public string PromotionGroupId;

		[DataMember]
		[EnumAsString]
		public ShopWidgetAction Action;

		public ProductData Product
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
