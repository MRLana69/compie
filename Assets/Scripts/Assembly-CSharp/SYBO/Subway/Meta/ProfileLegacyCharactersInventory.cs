using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyCharactersInventory
	{
		[DataMember]
		public CharacterOutfitIdentifier SelectedCharacter;

		[DataMember]
		public List<OwnedCharacterStateV1> OwnedCharacters;
	}
}
