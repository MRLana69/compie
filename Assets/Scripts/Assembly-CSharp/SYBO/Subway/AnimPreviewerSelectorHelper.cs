using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public static class AnimPreviewerSelectorHelper
	{
		private const string separator = "_";

		private const string separatorDot = ".";

		private const string UpgradePrefix = "Upgrade";

		private const string BoardPrefix = "Board";

		private const string CharactersLocalPath = "Assets/Art/Characters";

		private const string BaseCharactersContentPath = "Art/Characters";

		private const string OutfitsFolder = "Outfits";

		private const string ConfigSufix = "_Config.asset";

		private const string BaseHoveboardsContentPath = "Art/Boards";

		private const string PrefabsFolder = "Prefabs";

		private const string VariantsFolder = "Upgrades";

		private static Dictionary<string, List<string>> _charactersData;

		private static Dictionary<string, List<string>> _boardsData;

		private static Dictionary<string, CharacterPreviewData> _characterPreviewData;

		private static List<AnimationClip> _allCharacterAnimationClip;

		private static List<CharacterPreviewData> _allCharacterPreviewData;

		private static List<string> _allCharacterAnimationNames;

		public static List<string> GetCharactersList()
		{
			return null;
		}

		public static List<List<string>> GetOutfitsList()
		{
			return null;
		}

		public static List<string> GetCharacterOutfits(string id)
		{
			return null;
		}

		public static CharacterConfig GetCharacterConfig(string id)
		{
			return null;
		}

		private static void InitAvailableCharacters()
		{
		}

		public static List<string> GetBoardsList()
		{
			return null;
		}

		public static List<string> GetBoardUpgrades(string id)
		{
			return null;
		}

		private static void InitAvailableBoards()
		{
		}

		public static List<string> GetCharacterAnimationsFor(string characterID)
		{
			return null;
		}

		public static List<string> GetAllCharacterAnimations(string initialSelectedCharacter)
		{
			return null;
		}

		private static void InitCharacterAnimationsList()
		{
		}

		public static AnimationClip GetCharacterAnimationClip(string charID, string clipName)
		{
			return null;
		}

		public static AnimationClip GetCharacterAnimationClip(string clipName)
		{
			return null;
		}
	}
}
