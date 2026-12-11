using System;
using UnityEngine;

namespace Kiloo.Common.Plugins.DeviceUtility.Internal
{
	internal class DeviceUtilitySimulated : MonoBehaviour, IDeviceUtilityPlatformBridge
	{
		private const string ASSETS_FOLDER = "Assets";

		private const string EDITOR_CACHE_FOLDER = "EditorCache";

		private static float MINIMUM_INCHES_REQUIRED_FOR_TABLET;

		private const int SIMULATED_ANDROID_BUNDLE_VERSION_CODE = 1;

		private const int SIMULATED_ANDROID_API_LEVEL = 8;

		private const bool SIMULATED_IOS_OTHER_AUDIO_PLAYING = false;

		private Action<string> _simulatedOnDismissed;

		private bool _showingPopup;

		private string _titleText;

		private string _messageText;

		private string _dismissText;

		private string _optionalButton1Text;

		private string _optionalButton2Text;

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

		public void ShowNativePopup(string title, string message, string dismissButton, string positiveButton, string negativeButton, Action<string> onDismissed)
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

		public bool IsTablet()
		{
			return false;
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

		public string GetAndroidAdvertisingID()
		{
			return null;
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

		public bool CanWeSendUserToAppSettings()
		{
			return false;
		}

		public void SendUserToAppSettings()
		{
		}

		private void OnGUI()
		{
		}

		private void SimClosePopup()
		{
		}

		private void TriggerNativePopupDismissEvent(Action<string> onDismissed, string button)
		{
		}

		public static DeviceUtilitySimulated CreatePlugin()
		{
			return null;
		}
	}
}
