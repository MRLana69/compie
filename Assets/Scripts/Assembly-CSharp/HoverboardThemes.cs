using System.Collections.Generic;
using Info;
using UnityEngine;

public class HoverboardThemes
{
	public class HoverboardTheme
	{
		public int price;

		public PurchaseData.UnlockType unlockType;

		public Color32 buttonBgColor;

		public Color32 buttonIconColor;

		public bool isNewInThisUpdate;

		public string title;

		public UIOrder uiOrder;

		public Hoverboard.BoardAbility power;

		public ThemeIdentifier identifier;

		public string iconName;

		public string GetAnalyticsReadablePowerName()
		{
			return null;
		}
	}

	public enum UIOrder
	{
		First = 0,
		Second = 1
	}

	public enum ThemeIdentifier
	{
		none = 0,
		heroboardTheme01 = 1,
		heroboardTheme02 = 2,
		starboardTheme01 = 3,
		starboardTheme02 = 4,
		greatWhiteTheme01 = 5,
		greatWhiteTheme02 = 6,
		surfboardTheme01 = 7,
		surfboardTheme02 = 8,
		monsterTheme1 = 9,
		monsterTheme2 = 10,
		snowboardTheme1 = 11,
		snowboardTheme2 = 12,
		miamiTheme1 = 13,
		miamiTheme2 = 14,
		skullfireTheme1 = 15,
		romeTheme01 = 16,
		skullfireTheme02 = 17,
		lumberjackTheme01 = 18,
		lumberjackTheme02 = 19,
		romeTheme02 = 20,
		londonBoard01Theme01 = 21,
		londonBoard01Theme02 = 22,
		chicky01Theme01 = 23,
		chicky01Theme02 = 24,
		veniceBoard02Theme01 = 25,
		transylvaniaBoard01Theme01 = 26,
		sanfranciscoBoard01Theme01 = 27,
		arabiaBoard01Theme01 = 28,
		bangkokBoard01Theme01 = 29,
		cairoBoard02Theme01 = 30,
		cairoBoard02Theme02 = 31,
		starterPackBoard01Theme01 = 32,
		starterPackBoard01Theme02 = 33,
		mumbaiBoard02Theme01 = 34,
		mumbaiBoard02Theme02 = 35,
		hongKongBoard01Theme01 = 36,
		marrakeshBoard02Theme01 = 37,
		marrakeshBoard02Theme02 = 38,
		rioBoard03Theme01 = 39,
		rioBoard03Theme02 = 40,
		julyBoardTheme01 = 41,
		julyBoardTheme02 = 42
	}

	public static readonly Dictionary<Boards.BoardId, List<HoverboardTheme>> hoverboardCustomThemes;

	public static HoverboardTheme GetThemeAbility(Boards.BoardId board, Hoverboard.BoardAbility ability)
	{
		return null;
	}

	public static string GetBoardPowerName(Boards.BoardId board, Hoverboard.BoardAbility power)
	{
		return null;
	}

	public static int GetIndexForTheme(Boards.BoardId boardId, ThemeIdentifier themeIdentifier)
	{
		return 0;
	}

	public static int GetThemeIndexForPower(Boards.BoardId boardId, Hoverboard.BoardAbility power)
	{
		return 0;
	}

	public static ThemeIdentifier GetThemeIdentifier(Boards.BoardId bId, int tIndex)
	{
		return ThemeIdentifier.none;
	}

	public static List<HoverboardTheme> TryGetCustomThemesForBoard(Boards.BoardId boardId)
	{
		return null;
	}

	public static void VerifyData()
	{
	}

	private static void ValidateUIOrder(KeyValuePair<Boards.BoardId, List<HoverboardTheme>> themeSet)
	{
	}
}
