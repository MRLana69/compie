using System;
using System.Collections.Generic;

namespace Info
{
	public static class Boards
	{
		public enum BoardId
		{
			normal = 0,
			bouncer = 1,
			lowrider = 2,
			snowboard = 3,
			surfboard = 4,
			theoriginal = 5,
			starboard = 6,
			miami = 7,
			monster = 8,
			skullfire = 9,
			liberty = 10,
			speedboard = 11,
			toucan = 12,
			treehugger = 13,
			chick = 14,
			rome = 15,
			soccer = 16,
			theOutback = 17,
			greatWhiteWakeboard = 18,
			cherry = 19,
			kitty = 20,
			hotrod = 21,
			flamingo = 22,
			rose = 23,
			panda = 24,
			dragon = 25,
			moscowBoard01 = 26,
			halloweenBoard01 = 27,
			londonBoard01 = 28,
			londonBoard02 = 29,
			mumbaiBoard01 = 30,
			teleboard = 31,
			gliderboard = 32,
			seoulBoard01 = 33,
			mexicoBoard01 = 34,
			vancouverBoard01 = 35,
			saopauloBoard01 = 36,
			losangelesBoard01 = 37,
			cairoBoard01 = 38,
			bangkokBoard01 = 39,
			londonBoard03 = 40,
			lasVegasBoard01 = 41,
			hawaiiBoard01 = 42,
			arabiaBoard01 = 43,
			veniceBoard01 = 44,
			rioBoard01 = 45,
			sydneyBoard01 = 46,
			greeceBoard01 = 47,
			kenyaBoard01 = 48,
			transylvaniaBoard01 = 49,
			northpoleBoard01 = 50,
			sanfranciscoBoard01 = 51,
			pragueBoard01 = 52,
			madagascarBoard01 = 53,
			sydneyBoard02 = 54,
			peruBoard01 = 55,
			singaporeBoard01 = 56,
			veniceBoard02 = 57,
			rioBoard02 = 58,
			icelandBoard01 = 59,
			havanaBoard01 = 60,
			halloweenBoard02 = 61,
			washingtonBoard01 = 62,
			northpoleBoard02 = 63,
			amsterdamBoard01 = 64,
			arabiaBoard02 = 65,
			monacoBoard01 = 66,
			hawaiiBoard02 = 67,
			copenhagenBoard01 = 68,
			birthdayBoard01 = 69,
			marrakeshBoard01 = 70,
			shanghaiBoard01 = 71,
			barcelonaBoard01 = 72,
			mexicoBoard02 = 73,
			stPetersburgBoard01 = 74,
			cairoBoard02 = 75,
			chicagoBoard01 = 76,
			parisBoard01 = 77,
			buenosAiresBoard01 = 78,
			veniceBeachBoard01 = 79,
			mumbaiBoard02 = 80,
			starterPackBoard01 = 81,
			newYorkBoard01 = 82,
			berlinBoard01 = 83,
			hongKongBoard01 = 84,
			marrakeshBoard02 = 95,
			rioBoard03 = 96,
			atlantaBoard01 = 98,
			harbinBoard01 = 99,
			sanfranciscoBoard02 = 100,
			zurichBoard01 = 101,
			dubaiBoard01 = 104,
			macauBoard01 = 105,
			julyBoard = 106
		}

		public class Board
		{
			public string name;

			public string boardModelName;

			public int price;

			public PurchaseData.UnlockType unlockType;

			public string tokenSprite2dName;

			public string description;

			public string limitedDescription;

			public bool isNewInThisUpdate;

			public bool hasOnlineTimeLimit;

			public DateTime defaultExpirationTime;

			public DateTime defaultStartDate;

			public bool overrideDynamicIapIdAndroid;

			public bool overrideDynamicIapIdiOS;

			public bool overrideDynamicIapIdKindle;

			public string dynamicIapId;

			public bool isPartOfBundle;
		}

		public const string ONLINE_SETTINGS_BOARD_PREFIX_EXPIRE = "hoverboard_expiretime_";

		public const string ONLINE_SETTINGS_BOARD_PREFIX_START = "hoverboard_starttime_";

		public static readonly Dictionary<BoardId, Board> boardData;

		public static List<BoardId> boardOrder;

		public static string[] GetAllBoardNames()
		{
			return null;
		}
	}
}
