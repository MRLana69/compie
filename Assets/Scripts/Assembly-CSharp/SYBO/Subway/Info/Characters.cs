using System;
using System.Collections.Generic;
using Info;

namespace SYBO.Subway.Info
{
	public class Characters
	{
		public enum CharacterId
		{
			slick = 0,
			tricky = 1,
			fresh = 2,
			spike = 3,
			yutani = 4,
			frank = 5,
			frizzy = 6,
			king = 7,
			lucy = 8,
			ninja = 9,
			tag = 10,
			tasha = 11,
			zoe = 12,
			brody = 13,
			princek = 14,
			zombiejake = 15,
			elftricky = 16,
			tony = 17,
			carmen = 18,
			roberto = 19,
			kim = 20,
			harumi = 21,
			nick = 22,
			coco = 23,
			monkeyking = 24,
			moscowCharacter01 = 25,
			halloweenCharacter01 = 26,
			londonCharacter01 = 27,
			mumbaiCharacter01 = 28,
			seoulCharacter01 = 29,
			mexicoCharacter01 = 30,
			vancouverCharacter01 = 31,
			saopauloCharacter01 = 32,
			losangelesCharacter01 = 33,
			cairoCharacter01 = 34,
			bangkokCharacter01 = 35,
			facebookRewardCharacter01 = 36,
			londonCharacter02 = 37,
			lasVegasCharacter01 = 38,
			hawaiiCharacter01 = 39,
			arabiaCharacter01 = 40,
			veniceCharacter01 = 41,
			greeceCharacter01 = 42,
			kenyaCharacter01 = 43,
			transylvaniaCharacter01 = 44,
			sanfranciscoCharacter01 = 45,
			pragueCharacter01 = 46,
			madagascarCharacter01 = 47,
			peruCharacter01 = 48,
			singaporeCharacter01 = 49,
			icelandCharacter01 = 50,
			havanaCharacter01 = 51,
			washingtonCharacter01 = 52,
			holidayCharacter2016 = 53,
			amsterdamCharacter01 = 54,
			monacoCharacter01 = 55,
			copenhagenCharacter01 = 56,
			marrakeshCharacter01 = 57,
			shanghaiCharacter01 = 58,
			barcelonaCharacter01 = 59,
			mexicoCharacter02 = 60,
			stPetersburgCharacter01 = 61,
			chicagoCharacter01 = 62,
			buenosAiresCharacter01 = 63,
			veniceBeachCharacter01 = 64,
			firstPurchaseBonusCharacter01 = 65,
			berlinCharacter01 = 66,
			hongKongCharacter01 = 67,
			newOrleansCharacter01 = 68,
			atlantaCharacter01 = 69,
			graffitiGirl = 70,
			zurichCharacter01 = 71,
			easterSpecialCharacter01 = 72,
			guangzhouCharacter01 = 73,
			dubaiCharacter01 = 104,
			macauCharacter01 = 105
		}

		public class Model
		{
			public string name;

			public string modelName;

			public int Price;

			public PurchaseData.UnlockType unlockType;

			public string tokenName;

			public string tokenSprite2dName;

			public MissionTarget missionTargetKey;

			public string characterLimitedDescription;

			public bool isNewInThisUpdate;

			public bool hasOnlineSettings;

			public DateTime defaultExpirationDate;

			public DateTime defaultStartDate;

			public bool overrideDynamicIapIdAndroid;

			public bool overrideDynamicIapIdiOS;

			public bool overrideDynamicIapIdKindle;

			public string dynamicIapId;

			public bool isPartOfBundle;
		}

		public const string ONLINE_SETTINGS_CHARACTER_PREFIX_EXPIRE = "character_expiretime_";

		public const string ONLINE_SETTINGS_CHARACTER_PREFIX_START = "character_starttime_";

		public static readonly Dictionary<CharacterId, Model> characterData;

		public static List<CharacterId> characterOrder;

		public static CharacterId? GetCharacterTypeForName(string name)
		{
			return null;
		}
	}
}
