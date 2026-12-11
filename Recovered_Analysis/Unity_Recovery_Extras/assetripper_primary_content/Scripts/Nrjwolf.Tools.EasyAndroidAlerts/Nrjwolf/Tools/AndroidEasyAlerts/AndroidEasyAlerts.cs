using UnityEngine;

namespace Nrjwolf.Tools.AndroidEasyAlerts;

public class AndroidEasyAlerts
{
	private const string k_PluginNativeAlerts = "nrjwolf.androidtools.unity.NativeAlerts";

	private static AndroidJavaClass m_PluginClass;

	private static AndroidJavaObject m_PluginInstance;

	internal static AlertButton[] m_CurrentAlertButtons;

	private static AndroidJavaClass PluginClass => null;

	private static AndroidJavaObject PluginInstance => null;

	public static void ShowAlert(string title, string message, params AlertButton[] buttons)
	{
	}

	public static void ShowToast(string text, bool isLongDuration = false)
	{
	}
}
