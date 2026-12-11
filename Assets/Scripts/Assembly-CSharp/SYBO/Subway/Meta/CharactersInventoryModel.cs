using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class CharactersInventoryModel : ModelBase
	{
		private readonly List<string> ExpirationHelper;

		public const string FilePath = "characters_inventory.json";

		[DataMember]
		public CharacterOutfitIdentifier SelectedCharacter;

		[DataMember]
		public CharacterOutfitIdentifier LastPermanentSelectedCharacter;

		[DataMember]
		public Dictionary<string, ExpirableValue<OwnedCharacterState>> OwnedCharacters;

		public override string Identifier => null;

		public override string FileName => null;

		public OwnedCharacterState GetFirstAvailable()
		{
			return null;
		}

		public OwnedCharacterState GetCharacter(string characterId)
		{
			return null;
		}

		public void SelectCharacterOutfit(CharacterOutfitIdentifier characterOutfit)
		{
		}

		private bool IsTemporaryOwnership(CharacterOutfitIdentifier characterOutfit)
		{
			return false;
		}

		public bool HasOutfit(CharacterOutfitIdentifier characterOutfit)
		{
			return false;
		}

		public OwnedCharacterState TryCharacter(CharacterOutfitIdentifier characterOutfit)
		{
			return null;
		}

		public OwnedCharacterState AddCharacter(CharacterOutfitIdentifier characterOutfit, ExpirationType expirationType = ExpirationType.None, long expirationValue = 0L)
		{
			return null;
		}

		public int NumberOfOwnedCharacter()
		{
			return 0;
		}

		public int NumberOfOwnedOutfits()
		{
			return 0;
		}

		public void CheckExpired(long clientUnixTime)
		{
		}

		public void ConsumeCharacterUsage()
		{
		}

		public bool OwnsSelectedOutfit()
		{
			return false;
		}

		public bool IsSelectedOutfitBorrowed()
		{
			return false;
		}

		public void ForceSelectedOutfitAsBorrowed(bool borrowed)
		{
		}
	}
}
