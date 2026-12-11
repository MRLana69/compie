using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Plugins.DeviceUtility.Internal
{
	internal class DeviceUtilityAndroid : MonoBehaviour, IDeviceUtilityPlatformBridge
	{
		private const char PARAMETER_SEPARATOR = ';';

		private const string OS_IDENTIFIER = "android";

		private AndroidJavaObject _androidBridge;

		private const int ANDROID_BUTTON_POSITIVE = -1;

		private const int ANDROID_BUTTON_NEGATIVE = -2;

		private const int ANDROID_BUTTON_NEUTRAL = -3;

		private const string CALLBACK_RECEIVER_NAME = "DeviceUtility Receiver";

		public bool hasPhysicalBackButton => false;

		public bool isKindleDevice => false;

		private static void LogError(string msg)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}

		[UsedImplicitly]
		private void Awake()
		{
		}

		[UsedImplicitly]
		private void _callback_alertViewDidDismissWithButtonIndex(string message)
		{
		}

		public bool CanWeSendUserToAppSettings()
		{
			return false;
		}

		public void SendUserToAppSettings()
		{
		}

		public bool IsTablet()
		{
			return false;
		}

		public string GetBuildIdentifier()
		{
			return null;
		}

		public void SetKeyboardReturnType(int returnKeyType)
		{
		}

		public void SetDeviceUtilityDebugEnabled(bool val)
		{
		}

		public string GetUserDataPath()
		{
			return null;
		}

		public string GetCachePath()
		{
			return null;
		}

		public string GetDeviceIdentifier()
		{
			return null;
		}

		public string GetBundleVersion()
		{
			return null;
		}

		public string GetBundleIdentifier()
		{
			return null;
		}

		public string GetLocale()
		{
			return null;
		}

		public string GetUnfilteredLocale()
		{
			return null;
		}

		public string GetOSVersion()
		{
			return null;
		}

		public string GetOSIdentifier()
		{
			return null;
		}

		public void ShowNativePopup(string title, string message, string cancelButton, string optionalButton1, string optionalButton2, Action<string> onDismissed)
		{
		}

		public void SetDeviceClipBoard(string text)
		{
		}

		public int GetDeviceFreeMemory()
		{
			return 0;
		}

		public int GetCurrentMemoryUsage()
		{
			return 0;
		}

		public int GetPeakMemoryUsage()
		{
			return 0;
		}

		public int GetMemoryUsageLimit()
		{
			return 0;
		}

		public int GetBatteryLevel()
		{
			return 0;
		}

		public float GetBatteryTemperature()
		{
			return 0f;
		}

		public int GetFreeDiskSpace()
		{
			return 0;
		}

		public int GetTotalDiskSpace()
		{
			return 0;
		}

		public int GetFreeSDCardSpace()
		{
			return 0;
		}

		public int GetTotalSDCardSpace()
		{
			return 0;
		}

		public string GetAndroidExternalSavePath()
		{
			return null;
		}

		public int GetAndroidApiLevel()
		{
			return 0;
		}

		public int GetAndroidVersionCode()
		{
			return 0;
		}

		public int GetAndroidTopCutout()
		{
			return 0;
		}

		public int GetAndroidBottomCutout()
		{
			return 0;
		}

		public bool GetIOSOtherAudioPlaying()
		{
			return false;
		}

		public string GetUserLibraryPathiOS()
		{
			return null;
		}

		public string GetUserDocumentsPathiOS()
		{
			return null;
		}

		public string GetUserTempPathiOS()
		{
			return null;
		}

		public string GetiOSBuildNumber()
		{
			return null;
		}

		public void MakeIOSNSLog(string message)
		{
		}

		public void DismissKeyboard()
		{
		}

		public static DeviceUtilityAndroid CreatePlugin()
		{
			return null;
		}
	}
}
