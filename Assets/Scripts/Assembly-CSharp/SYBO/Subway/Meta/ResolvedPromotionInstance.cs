using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ResolvedPromotionInstance
	{
		[DataMember]
		public DateTime OfferTime;

		[DataMember]
		public string TimeSlotId;

		[DataMember]
		public Dictionary<string, ResolvedPromotionProduct> ProductsOffered;

		public void AddProduct(ProductData productData)
		{
		}

		public void AddProduct(string id)
		{
		}

		public void AddProduct(string id, Currency price, int amount)
		{
		}

		public ResolvedPromotionProduct GetProduct(string id)
		{
			return null;
		}
	}
}
