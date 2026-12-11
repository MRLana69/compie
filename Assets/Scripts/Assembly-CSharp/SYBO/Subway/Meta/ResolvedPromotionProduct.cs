using System;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ResolvedPromotionProduct
	{
		[DataMember]
		public string Id;

		[DataMember]
		public int PurchaseCount;

		[DataMember]
		public DynamicProductContent ProductContent;

		public bool IsDynamicProduct => false;

		public bool MatchesSale(SalesData sale)
		{
			return false;
		}
	}
}
