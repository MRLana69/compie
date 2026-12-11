using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

public class NotificationsObserver : MonoBehaviour
{
	public delegate void NotificationHandler(Notification notification);

	private static readonly IJsonSerializer _jsonConverter;

	private const string TITLE_DICT_KEY = "title";

	private const string MESSAGE_DICT_KEY = "message";

	private const string TYPE_DICT_KEY = "type";

	private const string SOUNDNAME_DICT_KEY = "soundName";

	private const string USERINFO_DICT_KEY = "userInfo";

	private static NotificationsObserver _instance;

	[CompilerGenerated]
	private NotificationHandler m_onNotificationReceived;

	[CompilerGenerated]
	private Action<Notification> m_onNotificationPressed;

	public static NotificationsObserver instance => null;

	public event NotificationHandler onNotificationReceived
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

	public event Action<Notification> onNotificationPressed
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

	private void Awake()
	{
	}

	[UsedImplicitly]
	private void OnApplicationPause(bool pause)
	{
	}

	private bool DidAppStartFromNotificationAndroid(out Notification notification)
	{
		notification = null;
		return false;
	}

	private bool DidAppStartFromNotificationIOS(out Notification notification)
	{
		notification = null;
		return false;
	}

	private void Start()
	{
	}

	private void onAndroidNotificationReceived()
	{
	}

	private void alertListeners(string title, string message, string type, Dictionary<string, object> userInfo, string soundName = "")
	{
	}

	public static void LogError(string msg, UnityEngine.Object context = null)
	{
	}

	public static void LogWarning(string msg, UnityEngine.Object context = null)
	{
	}

	public static void Log(string msg, UnityEngine.Object context = null)
	{
	}
}
