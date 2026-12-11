using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public static class DebugContentInjector
	{
		private const string separator = "_";

		private const string separatorDot = ".";

		private const string UpgradePrefix = "Upgrade";

		private const string BoardPrefix = "Board";

		private const string BaseCharactersContentPath = "Art/Characters";

		private const string OutfitsFolder = "Outfits";

		private const string CharactersNameKey = "Characters.";

		private const string NameKey = ".name";

		private const string BaseHoveboardsContentPath = "Art/Boards";

		private const string PrefabsFolder = "Prefabs";

		private const string VariantsFolder = "Upgrades";

		public static void AddNewContentCharacters(CharacterDataCollection dataCollection, ProductDataCollection productCollection, ShopData shopData)
		{
		}

		public static void AddNewContentCharacters(List<CharacterData> newCharactersData)
		{
		}

		public static void AddNewContentBoards(BoardDataCollection boardCollection, ProductDataCollection productCollection, ShopData shopData)
		{
		}

		public static void AddNewContentBoards(List<BoardData> newBoardsData)
		{
		}

		public static List<CharacterData> GetNewCharactersFromContent(CharacterDataCollection dataCollection, bool checkVersusData = true)
		{
			return null;
		}

		private static bool ShouldAddCharacter(CharacterData data, List<string> outfits)
		{
			return false;
		}

		private static List<ProductData> AddProductsForCharacter(CharacterData data, ProductDataCollection productCollection)
		{
			return null;
		}

		public static string GetCharacterIdFromFile(string path)
		{
			return null;
		}

		public static List<string> GetCharacterOutfitsFromDirectory(string path)
		{
			return null;
		}

		private static string ExtractIdFromFileName(string fileName, string separator)
		{
			return null;
		}

		public static string GetIdToLower(string id)
		{
			return null;
		}

		public static List<BoardData> GetNewBoardsFromContent(BoardDataCollection dataCollection, bool checkVersusData = true)
		{
			return null;
		}

		private static bool ShouldAddBoard(BoardData data, List<string> boardVariants)
		{
			return false;
		}

		public static string ExtractBoardIdFromPath(string path, string prefix)
		{
			return null;
		}

		public static List<string> GetBoarVariantsFromDirectory(string path)
		{
			return null;
		}

		private static List<ProductData> AddProductsForBoard(BoardData data, ProductDataCollection productCollection)
		{
			return null;
		}

		private static void AddProductsToGroup(ShopData shopData, List<ProductData> products, string productGroupId)
		{
		}

		private static ProductData CreateBoardProduct(string id, string itemId)
		{
			return null;
		}

		public static void InjectPromotions(ProductDataCollection productCollection, PromotionDataCollection promotionsCollection)
		{
		}

		public static void InjectPromotions(ProductDataCollection productCollection, PromotionDataCollection promotionsCollection, string[] productIds)
		{
		}
	}
}
