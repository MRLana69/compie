using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	public class CurrencyPackVisualsCollection
	{
		[DataMember]
		public string ID;

		[DataMember]
		public string IconId;

		[DataMember]
		public List<CurrencyPackVisualData> Packs;
	}
}
