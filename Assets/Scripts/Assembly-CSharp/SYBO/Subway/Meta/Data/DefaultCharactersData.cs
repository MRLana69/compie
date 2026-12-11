using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class DefaultCharactersData
	{
		[DataMember]
		public string[] StartingCharacterIDs;

		[DataMember]
		public string FacebookLoginCharacterID;

		[DataMember]
		public string FirstIAPCharacterID;

		[Required]
		[DataMember]
		public string[] TokenCharacterIds;

		private string _tokenCharacterIdsKey;

		public CharacterData[] TokenCharacters => null;
	}
}
