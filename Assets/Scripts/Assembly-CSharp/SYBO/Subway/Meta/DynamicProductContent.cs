using System;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class DynamicProductContent
	{
		[DataMember]
		public int ItemAmount;

		[DataMember]
		public Currency Price;

		public bool MatchesContent(SalesData salesData)
		{
			return false;
		}
	}
}
