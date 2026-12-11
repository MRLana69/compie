using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CrewBonusEntryData
	{
		[DataMember]
		public string CrewId;

		[DataMember]
		public int Bonus;
	}
}
