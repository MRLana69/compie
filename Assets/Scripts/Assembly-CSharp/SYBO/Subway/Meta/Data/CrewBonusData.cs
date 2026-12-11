using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CrewBonusData
	{
		[DataMember]
		public CrewBonusEntryData[] CharacterCrew;

		[DataMember]
		public CrewBonusEntryData[] BoardCrew;

		public CrewBonusEntryData BonusEntryForCharacter(string id)
		{
			return null;
		}

		public CrewBonusEntryData BonusEntryForBoard(string id)
		{
			return null;
		}
	}
}
