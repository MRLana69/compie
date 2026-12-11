using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ReviveWithMultipleBonusData : ReviveData
	{
		[DataMember]
		[Required]
		public string[] MainBonusTables;

		[DataMember]
		[Required]
		public string[] SecondayBonusTables;

		[DataMember]
		[Required]
		public string FallbackBonusTable;

		[DataMember]
		[Required]
		public IllegalBonusCombination[] IllegalBonusCombinations;

		public bool IsIllegalCombination(List<string> dataIDs, string itemID)
		{
			return false;
		}
	}
}
