using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Info
{
	public class OnlineSettings
	{
		public const string DISABLED_SETTING = "disabled";

		private const string PLATFORM = "android";

		private const string URL = "/newonlinesettings.php";

		private static readonly char[] LINEBREAK_CHARS;

		private const string FILE_SECRET = "pdvshbhkndf92k19zvbckawd92fjk";

		private const int FILEFORMAT_VERSION = 1;

		private static OnlineSettings _instance;

		private Dictionary<string, string> _settings;

		private bool _isDownloading;

		private GameObject _downloadGameObject;

		private Action _onFinishedDownloadingOnlineSettingsHandler;

		public Action<bool> onOnlineSettingsDownloadResult;

		private string _checksumToShow;

		public Dictionary<string, string> rawSettings => null;

		public static bool isInstanced => false;

		public static OnlineSettings instance => null;

		public bool isDownloading => false;

		private OnlineSettings()
		{
		}

		public void AddOnFinishedDownloadingOnlineSettingsHandler(Action handler)
		{
		}

		public void RemoveOnFinishedDownloadingOnlineSettingsHandler(Action handler)
		{
		}

		public void DownloadNow()
		{
		}

		public double GetValue(string key, double defaultValue)
		{
			return 0.0;
		}

		public float GetValue(string key, float defaultValue)
		{
			return 0f;
		}

		public int GetValue(string key, int defaultValue)
		{
			return 0;
		}

		public uint GetValue(string key, uint defaultValue)
		{
			return 0u;
		}

		public string GetValue(string key, string defaultValue)
		{
			return null;
		}

		public bool GetValue(string key, bool defaultValue)
		{
			return false;
		}

		public bool TryGetValue(string key, out string valueString)
		{
			valueString = null;
			return false;
		}

		public bool HasValue(string key)
		{
			return false;
		}

		public string GetCurrentPlatform()
		{
			return null;
		}

		public string GetCurrentPlatformPretty()
		{
			return null;
		}

		public string GetChecksumToShow()
		{
			return null;
		}

		private IEnumerator DownloadCoroutine()
		{
			return null;
		}

		private void SetCurrentChecksum(string response)
		{
		}

		private static bool ValidateChecksum(string response)
		{
			return false;
		}

		private void LoadFromFile()
		{
		}

		private void SaveToFile()
		{
		}

		private static string GetSaveDataPath()
		{
			return null;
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
	}
}
