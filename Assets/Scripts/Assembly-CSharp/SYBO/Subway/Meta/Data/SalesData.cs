using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class SalesData : IWeightedElement
	{
		[DataMember]
		public string ProductGroupID;

		[DataMember]
		public string ProductID;

		[DataMember]
		public string NestedPromotionID;

		[DataMember]
		public int ItemAmount;

		[DataMember]
		public Currency DiscountPrice;

		[DataMember]
		public float DiscountPercentage;

		[DataMember]
		public string ReplacementProductID;

		[DataMember]
		public int PurchaseCap;

		[DataMember]
		public int Weight;

		[NonSerialized]
		private PromotionData _nestedPromotion;

		int IWeightedElement.Weight => 0;

		public bool IsValidSale => false;

		public bool IsProductSale => false;

		public bool IsGroupSale => false;

		public TimeSlotData TimeSlot { get; set; }

		public ProductData ReplacementProduct { get; set; }

		public PromotionData NestedPromotion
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
