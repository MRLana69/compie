using System;
using System.Collections.Generic;
using SYBO.Components.Json;

namespace SYBO.Subway.Migration
{
	[Serializable]
	public class KilooCloudSave
	{
		public int obfuscatedCoins;

		public int obfuscatedKeys;

		public int obfuscatedUnrewardedCoins;

		public Dictionary<string, int> powerups;

		public Dictionary<string, int> upgrades;

		public Dictionary<string, BoardThemeLevels> boardThemeData;

		public List<string> unlockedCharacters;

		public Dictionary<string, int> collectedCharacterTokens;

		public Dictionary<string, int> selectedOutfits;

		public Dictionary<string, int[]> unlockedOutfits;

		public List<string> unlockedBoards;

		public int missionSetCompletedCount;

		public int[] currentMissionProgress;

		public int highScore;

		public bool[] unlockedTrophies;

		public Dictionary<string, AwardProgress> awardsProgress;

		public int[] statValues;

		public int[] mysteryBoxesOpened;

		public int completedRunCount;

		public string currentCharacterId;

		public string currentBoardId;

		public int wordHuntWordsInRow;

		public ManagerData managerData;

		[EnumAsString]
		public BundleTier lastPurchasedBundle;

		public bool hasDoubleCoinsUpgrade;

		public int inAppConsumablePurchaseCount;

		public int inAppNonConsumablePurchaseCount;

		public int inAppRestoredPurchaseCount;

		public int inAppLegacyPurchaseCount;

		public bool hasUserRecievedFreeTokenMysteryBox;

		public bool isTutorialCompleted;

		public string language;

		public bool soundEffectsEnabled;

		public bool musicEnabled;

		public bool topRunChallengersEnabled;

		public int localNotificationsEnabled;

		public bool HasDoneIAPPurchase => false;
	}
}
