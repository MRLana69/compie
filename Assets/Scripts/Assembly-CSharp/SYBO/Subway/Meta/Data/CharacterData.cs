using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CharacterData : SkinnableItemData, IJsonKey
	{
		private const string StringSeparatorDot = ".";

		private const string StringSeparator = "_";

		[JsonKey]
		[DataMember]
		public string ID;

		[Required]
		[DataMember]
		public OutfitData[] Outfits;

		[DataMember]
		public int Priority;

		public string JsonKey => null;

		public override string ItemId => null;

		public override int SkinCount => 0;

		public override RewardType ItemType => RewardType.Default;

		public OutfitData GetOutfit(int index)
		{
			return null;
		}

		public override ISkinData GetSkinData(int index)
		{
			return null;
		}

		public OutfitData GetOutfit(string id)
		{
			return null;
		}

		public OutfitData GetPreviousOutfit(string outfitId)
		{
			return null;
		}

		public string GetDefaultOutfitId()
		{
			return null;
		}

		public static CharacterData CreateCharacterDataFromID(string characterID, List<string> outfitIDs, int priority = 0)
		{
			return null;
		}
	}
}
