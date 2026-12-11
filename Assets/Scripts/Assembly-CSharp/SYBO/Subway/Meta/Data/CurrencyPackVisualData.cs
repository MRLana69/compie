using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CurrencyPackVisualData
	{
		[DataMember]
		public string IconId;

		[DataMember]
		public string ModelId;

		[DataMember]
		public int Min;

		[DataMember]
		public int Max;
	}
}
