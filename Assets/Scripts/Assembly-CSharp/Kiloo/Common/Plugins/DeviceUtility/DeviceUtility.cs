using System;
using Kiloo.Common.Plugins.DeviceUtility.Internal;

namespace Kiloo.Common.Plugins.DeviceUtility
{
	public static class DeviceUtility
	{
		private static IDeviceUtilityPlatformBridge _platformBridge;

		public static bool hasPhysicalBackButton => false;

		public static bool isKindleDevice => false;

		private static void LogError(string msg)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}

		private static bool CheckInstance()
		{
			return false;
		}

		public static void Init()
		{
		}

		public static bool IsSupportedOnPlatform()
		{
			return false;
		}

		public static void SetKeyboardReturnType(int keyboardReturnType)
		{
		}

		public static string GetUserDataPath()
		{
			return null;
		}

		public static string GetCachePath()
		{
			return null;
		}

		public static string GetDeviceIdentifier()
		{
			return null;
		}

		public static string GetBundleVersion()
		{
			return null;
		}

		public static string GetBundleIdentifier()
		{
			return null;
		}

		public static string GetLocale()
		{
			return null;
		}

		public static string GetUnfilteredLocale()
		{
			return null;
		}

		public static string GetOSVersion()
		{
			return null;
		}

		public static string GetOSIdentifier()
		{
			return null;
		}

		public static string GetBuildIdentifier()
		{
			return null;
		}

		public static void ShowNativePopup(string title, string message, string dismissButton, Action<string> onDismissed = null)
		{
		}

		public static void ShowNativePopup(string title, string message, string dismissButton, string optionalButton1, Action<string> onDismissed = null)
		{
		}

		public static void ShowNativePopup(string title, string message, string dismissButton, string optionalButton1, string optionalButton2, Action<string> onDismissed = null)
		{
		}

		public static void SetDeviceClipBoard(string text)
		{
		}

		public static int GetDeviceFreeMemory()
		{
			return 0;
		}

		public static int GetCurrentMemoryUsage()
		{
			return 0;
		}

		public static int GetPeakMemoryUsage()
		{
			return 0;
		}

		public static int GetMemoryUsageLimit()
		{
			return 0;
		}

		public static int GetBatteryLevel()
		{
			return 0;
		}

		public static float GetBatteryTemperature()
		{
			return 0f;
		}

		public static int GetFreeDiskSpace()
		{
			return 0;
		}

		public static int GetTotalDiskSpace()
		{
			return 0;
		}

		public static int GetFreeSDCardSpace()
		{
			return 0;
		}

		public static int GetTotalSDCardSpace()
		{
			return 0;
		}

		public static bool CanWeSendUserToAppSettings()
		{
			return false;
		}

		public static void SendUserToAppSettings()
		{
		}

		public static bool IsTablet()
		{
			return false;
		}

		public static string GetAndroidExternalSavePath()
		{
			return null;
		}

		public static int GetAndroidApiLevel()
		{
			return 0;
		}

		public static int GetAndroidVersionCode()
		{
			return 0;
		}

		public static int GetAndroidTopCutout()
		{
			return 0;
		}

		public static int GetAndroidBottomCutout()
		{
			return 0;
		}

		public static bool GetIOSOtherAudioPlaying()
		{
			return false;
		}

		public static string GetUserLibraryPathiOS()
		{
			return null;
		}

		public static string GetUserDocumentsPathiOS()
		{
			return null;
		}

		public static string GetUserTempPathiOS()
		{
			return null;
		}

		public static string GetiOSBuildNumber()
		{
			return null;
		}

		public static void MakeIOSNSLog(string message)
		{
		}

		public static void DismissKeyboard()
		{
		}
	}
}
