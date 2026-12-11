using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class OwnedCharacterState
	{
		[DataMember]
		public string ID;

		[DataMember]
		public List<ExpirableValue<string>> OwnedOutfits;

		[DataMember]
		public string LastSelectedOutfit;

		public void AddOutfit(string outfitId, ExpirationType expirationType = ExpirationType.None, long expirationValue = 0L)
		{
		}

		public bool HasOutfit(string outfitId)
		{
			return false;
		}

		public void RemoveOutfit(string outfitId)
		{
		}

		public void Merge(OwnedCharacterState otherCharacter)
		{
		}
	}
}
