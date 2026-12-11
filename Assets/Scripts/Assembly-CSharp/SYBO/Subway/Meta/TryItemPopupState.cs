using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TryItemPopupState
	{
		[DataMember]
		public int MinRunToShow;

		[DataMember]
		public int CurrentImpressions;

		[DataMember]
		public List<string> LastOfferedProducts;

		[DataMember]
		public bool ShouldOfferPurchase;
	}
}
