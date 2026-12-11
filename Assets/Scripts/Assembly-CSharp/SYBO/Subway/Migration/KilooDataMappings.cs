using System.Collections.Generic;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Migration
{
	public static class KilooDataMappings
	{
		public const string HoverboardKey = "hoverboard";

		public const string Headstart2000Key = "headstart2000";

		public const string ScoreboosterKey = "scorebooster";

		public const string PurchaseBonusCharacter = "firstPurchaseBonusCharacter01";

		public const string AwardCollectible = "Collectible";

		public const string AwardFinished = "Finished";

		public static readonly Dictionary<string, string> CharacterIDMapping;

		public static readonly Dictionary<string, string> BoardIDMapping;

		public static readonly Dictionary<string, string> BoardThemeMapping;

		public static readonly Dictionary<string, Dictionary<string, string>> BoardThemeSpecialMappings;

		public static readonly Dictionary<string, CurrencyType> CharacterTokenMapping;

		public static readonly List<int> MissionsNotMigrated;

		public static readonly Dictionary<string, string> AchievementIdMapping;

		public static readonly Dictionary<string, Stat> StatMapping;

		public static readonly Dictionary<Stat, string> TrophyMapping;

		public static readonly Dictionary<MysteryBoxType, string> MysteryBoxMapping;

		public static readonly string[] ValuePacks;
	}
}
