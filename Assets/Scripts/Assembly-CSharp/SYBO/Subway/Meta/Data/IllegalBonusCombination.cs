using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class IllegalBonusCombination
	{
		[Required]
		[DataMember]
		public string ValueA;

		[Required]
		[DataMember]
		public string ValueB;

		public bool IsIllegalCombination(List<string> dataIDs, string itemID)
		{
			return false;
		}
	}
}
