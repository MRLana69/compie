using System.Collections.Generic;
using SYBO.Subway.Info;
using UnityEngine;

namespace Info
{
	public class Outfits : ScriptableObject
	{
		private static Outfits _instance;

		public OutfitSet[] outfitSets;

		public static Outfits instance => null;

		public static List<Outfit> TryGetOutfitsForCharacter(Characters.CharacterId character)
		{
			return null;
		}

		public static Outfit GetOutfitForCharacter(Characters.CharacterId character, int outfitIndex)
		{
			return null;
		}

		public static int GetOutfitRequirementIndex(Characters.CharacterId character, int outfitIndex)
		{
			return 0;
		}

		public static int GetNextTokenUnlockableOutfitIndex(Characters.CharacterId characterId)
		{
			return 0;
		}

		public static bool HasCharacter(Characters.CharacterId key)
		{
			return false;
		}

		public static int GetThemeCount(Characters.CharacterId character)
		{
			return 0;
		}
	}
}
