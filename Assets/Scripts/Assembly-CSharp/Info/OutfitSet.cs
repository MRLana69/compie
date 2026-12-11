using System;
using SYBO.Subway.Info;
using UnityEngine;

namespace Info
{
	[Serializable]
	public class OutfitSet
	{
		public Outfit[] outfitList;

		private Characters.CharacterId? _parsedId;

		[SerializeField]
		private string _serializedCharacter;

		public Characters.CharacterId characterId
		{
			get
			{
				return Characters.CharacterId.slick;
			}
			set
			{
			}
		}

		public bool HasOutfitWithName(string outfitName)
		{
			return false;
		}
	}
}
