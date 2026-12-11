using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ReviveWithSingleBonusData : ReviveData
	{
		[DataMember]
		public string InitialBonusTable;

		[DataMember]
		public string SubsequentBonusTable;
	}
}
