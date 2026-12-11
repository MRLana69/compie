using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public struct CharacterOutfitIdentifier : IEquatable<CharacterOutfitIdentifier>, IItemSkinIdentifier
	{
		private static Dictionary<string, CharacterOutfitIdentifier> _cacheData;

		private const char StringSeparator = '.';

		public const string DefaultCharacterOutfit = "default";

		[DataMember]
		public string Character;

		[DataMember]
		public string Outfit;

		public static readonly CharacterOutfitIdentifier None;

		public string ItemId => null;

		public string SkinId => null;

		public bool IsDefault => false;

		public CharacterOutfitIdentifier(string character)
		{
			Character = null;
			Outfit = null;
		}

		public CharacterOutfitIdentifier(string character, string outfit)
		{
			Character = null;
			Outfit = null;
		}

		public static CharacterOutfitIdentifier FromIDs(string id, string outfitId)
		{
			return default;
		}

		public static CharacterOutfitIdentifier FromID(string id)
		{
			return default;
		}

		public static CharacterOutfitIdentifier DefaultFromCharacter(string character)
		{
			return default;
		}

		public override string ToString()
		{
			return null;
		}

		public static string BuildString(string character, string outfit)
		{
			return null;
		}

		public bool Equals(CharacterOutfitIdentifier other)
		{
			return false;
		}
	}
}
