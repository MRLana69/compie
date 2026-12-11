using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class OwnedCharacterStateV1
	{
		[DataMember]
		public string ID;

		[DataMember]
		public List<string> OwnedOutfits;

		[DataMember]
		public string LastSelectedOutfit;
	}
}
