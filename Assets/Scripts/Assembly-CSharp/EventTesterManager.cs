using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EventTesterManager
{
	private static EventTesterManager _instance;

	private Dictionary<string, string> _settings;

	[CompilerGenerated]
	private static Action m_OnEventTesterInfoChanged;

	public static EventTesterManager Instance => null;

	public static bool isInitialized => false;

	public static event Action OnEventTesterInfoChanged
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

	private EventTesterManager()
	{
	}

	public long GetEventEndTime()
	{
		return 0L;
	}

	public long GetEventStartTime()
	{
		return 0L;
	}

	public long GetEventID()
	{
		return 0L;
	}

	public SSEventType GetEventType()
	{
		return SSEventType.None;
	}

	public string GetEventValue()
	{
		return null;
	}

	public SSEventCategory GetEventCategory()
	{
		return SSEventCategory.None;
	}

	public void UpdateInfo(string eventType, string charType, string boardType, string eventCategory, string hoursLeft)
	{
	}

	private void UpdateTimeLimit(int hoursFromNow)
	{
	}

	private void UpdateSettingValue(string key, string value)
	{
	}
}
