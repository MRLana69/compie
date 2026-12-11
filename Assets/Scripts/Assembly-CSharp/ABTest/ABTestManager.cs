using System;
using System.Collections.Generic;
using AppRefresh;
using UnityEngine;

namespace ABTest
{
	public static class ABTestManager
	{
		private static List<string> _tags;

		private static Dictionary<string, ABTest> _tests;

		public static Action<string, string> onRegisterDailyReport;

		public static Action<string, int> onTagAdded;

		private static uint _boostsScreen;

		private static uint _earnCoinsScreen;

		private static uint _storeScreen;

		private static uint _quickStorePopup;

		public static bool isInitialized { get; private set; }

		public static void Initialize()
		{
		}

		private static void OnHasRefreshed(RefreshType refreshType)
		{
		}

		private static void SetupTestData()
		{
		}

		public static bool IsActive(string identifier)
		{
			return false;
		}

		public static string GetTag(string identifier)
		{
			return null;
		}

		public static string GetDefaultPayload(string identifier)
		{
			return null;
		}

		public static string GetPayloadString(string identifier)
		{
			return null;
		}

		public static bool GetPayloadBool(string identifier)
		{
			return false;
		}

		public static uint GetPayloadUInt(string identifier)
		{
			return 0u;
		}

		public static int GetPayloadInt(string identifier)
		{
			return 0;
		}

		private static void OnFinishedDownloadingOnlineSettings()
		{
		}

		private static void Update()
		{
		}

		private static void Update(ABTest test)
		{
		}

		private static void RegisterDailyReport(string identifier)
		{
		}

		private static void LoadTags()
		{
		}

		private static void SaveTags()
		{
		}

		private static bool IsDateToday(string previousDate)
		{
			return false;
		}

		public static void CountPages(string screenName)
		{
		}

		public static void SendPageCountFlurry()
		{
		}

		public static bool HasDebugPayload(string identifier)
		{
			return false;
		}

		public static string GetDebugPayload(string identifier)
		{
			return null;
		}

		public static void EnableDebugPayload(string identifier, string value)
		{
		}

		public static void DisableDebugPayload(string identifier)
		{
		}

		private static void LogWarn(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogErr(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
