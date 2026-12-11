using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class CharacterDataCollection
	{
		[DataMember]
		public DefaultCharactersData DefaultCharacters;

		[Required]
		[DataMember]
		public Dictionary<string, CharacterData> Characters;

		public void RegisterReferences()
		{
		}

		private Dictionary<string, CharacterData> GetCharacters()
		{
			return null;
		}

		public CharacterData GetCharacter(string characterId)
		{
			return null;
		}

		public OutfitData GetOutfit(string characterId, string outfitId)
		{
			return null;
		}

		public void AddCharacters(CharacterData[] data, CharacterDataCollection collection)
		{
		}

		public void AddCharacters(CharacterData[] data)
		{
		}
	}
}
