using System;
using System.Collections;
using System.Runtime.CompilerServices;
using AppRefresh;
using UnityEngine;

namespace WordHunt
{
	public class WordHuntManager
	{
		private enum WordHuntServerData
		{
			wordIndex = 0,
			dailyWord = 1,
			year = 2,
			checksum = 3,
			month = 4,
			day = 5,
			hour = 6,
			minute = 7,
			second = 8,
			expireSeconds = 9
		}

		public class WordHuntPayload
		{
			public bool todayCompleted;

			public int activeDayIndex;
		}

		public enum WordHuntRewardType
		{
			Coins = 0,
			MysteryBox = 1
		}

		public struct WordHuntReward
		{
			public WordHuntRewardType type;

			public int coins;

			public MysteryBox.Type mysteryBoxType;
		}

		private static readonly WordHuntReward[] REWARDS;

		private string[] _lastRawData;

		private DateTime _lastRequestTime;

		private static WordHuntManager _instance;

		[CompilerGenerated]
		private static Action m_OnPickedUpLetter;

		[CompilerGenerated]
		private static Action m_OnDailyWordInRowChanged;

		[CompilerGenerated]
		private static Action<int> m_OnDailyLetterCoinsRewarded;

		public static WordHuntManager instance => null;

		public static event Action OnPickedUpLetter
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action OnDailyWordInRowChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<int> OnDailyLetterCoinsRewarded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private WordHuntManager()
		{
		}

		private void AppHasRefreshed(RefreshType obj)
		{
		}

		private void AutoSyncer(string screenName)
		{
		}

		public void DownloadDaily()
		{
		}

		public void DownloadDailyIfExpired()
		{
		}

		private IEnumerator DownloadDailyCoroutine()
		{
			return null;
		}

		private bool IsAllowedToMakeRequest(DateTime time)
		{
			return false;
		}

		private void LoadFromRawData(string[] rawData)
		{
		}

		private void CalculateAndSaveLastKnownServerTime(string year, string month, string day, string hour, string minute, string second)
		{
		}

		private bool SHA1HashCheck(string[] rawData, string key)
		{
			return false;
		}

		private static string RandomString(int size)
		{
			return null;
		}

		private static int RandomNumber(int min, int max)
		{
			return 0;
		}

		private static string GenerateKey()
		{
			return null;
		}

		public static WordHuntPayload GetWordHuntPayload()
		{
			return null;
		}

		public static WordHuntReward GetRewardForDay(int dayIndex)
		{
			return default;
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		private static void InitWordHunt(string word, int secondsLeft)
		{
		}

		public static void PickedupLetter(char letter)
		{
		}

		public static char GetNewDailyLetter()
		{
			return '\0';
		}

		public static bool IsDailyWordComplete()
		{
			return false;
		}

		public static int GetWordHuntDaysInARow(out bool todayCompleted)
		{
			todayCompleted = default;
			return 0;
		}

		public static void CheckIfWeShouldRemoveProgressForDailyQuestInRow()
		{
		}

		public static bool IsActiveDailyLetterEvent()
		{
			return false;
		}

		public static bool HasTimeLeft()
		{
			return false;
		}

		static WordHuntManager()
		{
		}
	}
}
