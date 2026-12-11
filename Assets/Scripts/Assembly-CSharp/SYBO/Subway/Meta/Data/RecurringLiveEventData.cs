using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class RecurringLiveEventData
	{
		[DataMember]
		public AddProductToGroupData[] ProductToGroups;

		[DataMember]
		public TemporaryMultiplierData[] Multipliers;

		[DataMember]
		public CharacterSetSelectionData CharacterSetSelection;

		public TemporaryMultiplierData FindMultiplier(TemporaryMultiplierType type, string id)
		{
			return null;
		}

		public bool IsAddingProduct(string productId)
		{
			return false;
		}
	}
}
