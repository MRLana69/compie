using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class CharactersInventoryModelV1 : ModelBase
	{
		[DataMember]
		public CharacterOutfitIdentifier SelectedCharacter;

		[DataMember]
		public List<OwnedCharacterStateV1> OwnedCharacters;

		public override string Identifier => null;

		public override string FileName => null;
	}
}
