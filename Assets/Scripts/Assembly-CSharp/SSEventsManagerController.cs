using System;
using System.Collections;
using System.Runtime.CompilerServices;
using AppRefresh;
using SYBO.Subway.Info;
using UnityEngine;

public class SSEventsManagerController
{
	public static bool HasLoggedRouteEventWarning;

	public const string ONLINE_SETTING_EVENT_ID = "event_id";

	public const string ONLINE_SETTING_EVENT_START = "event_start";

	public const string ONLINE_SETTING_EVENT_END = "event_end";

	public const string ONLINE_SETTING_EVENT_VALUE = "event_value";

	public const string ONLINE_SETTING_EVENT_TYPE = "event_type";

	public const string ONLINE_SETTING_TITLE_FIRST = "event_popup_title_first";

	public const string ONLINE_SETTING_TITLE_SECOND = "event_popup_title_second";

	public const string ONLINE_SETTING_DESCRIPTION_FIRST = "event_popup_description_first";

	public const string ONLINE_SETTING_DESCRIPTION_SECOND = "event_popup_description_second";

	public const string ONLINE_SETTING_EVENT_CATEGORY = "event_category";

	public const string ONLINE_SETTING_EVENT_RIBBON_TEXT = "event_ribbon_text";

	public const string ONLINE_SETTING_EVENT_MEGA_JACKPOT_MB_VALUE = "event_jackpot_mysterybox_value";

	public const string ONLINE_SETTING_EVENT_MEGA_JACKPOT_SMB_VALUE = "event_jackpot_supermysterybox_value";

	public const string ONLINE_SETTING_EVENT_THEME = "event_theme";

	private IEventManager _currentEventManager;

	private static GameObject _eventTimerGameObject;

	private static MonoBehaviour _eventTimerMono;

	private bool _isInitialized;

	private static SSEventsManagerController _instance;

	[CompilerGenerated]
	private static Action m_OnSSEventStartedHandler;

	[CompilerGenerated]
	private static Action m_OnSSEventFinishedHandler;

	[CompilerGenerated]
	private static Action m_OnSSEventChangedHandler;

	public static SSEventsManagerController instance => null;

	public static event Action OnSSEventStartedHandler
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

	public static event Action OnSSEventFinishedHandler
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

	public static event Action OnSSEventChangedHandler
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

	private SSEventsManagerController()
	{
	}

	public void Initialize()
	{
	}

	private void OnHasRefreshed(RefreshType refreshType)
	{
	}

	public IEventManager GetActiveEventManager(SSEventType desiredEventType = SSEventType.None)
	{
		return null;
	}

	public T GetTypeOfActiveEventManager<T>()
	{
		return default;
	}

	public void RestoreBoardAfterEventIfNeeded()
	{
	}

	public long TimeLeftInSeconds()
	{
		return 0L;
	}

	public void CurrentEventHasBeenTriedNow()
	{
	}

	public bool HasTheCurrentEventBeenTried()
	{
		return false;
	}

	public bool DoesCharacterMatchCurrentEvent(Characters.CharacterId characterId)
	{
		return false;
	}

	private void StartEventTimer()
	{
	}

	private IEnumerator TimerToEventStart(long timeLeft)
	{
		return null;
	}

	private IEnumerator TimerToEventFinish(long timeLeft)
	{
		return null;
	}

	private long GetCurrentEventID()
	{
		return 0L;
	}

	private long EndTimestampForCurrentEventType()
	{
		return 0L;
	}

	private long StartTimestampForCurrentEventType()
	{
		return 0L;
	}

	private double GetUnixCurrentTimestamp()
	{
		return 0.0;
	}

	private bool IsAnyEventEnabled()
	{
		return false;
	}

	private SSEventType GetEnabledEventType()
	{
		return SSEventType.None;
	}

	private void SetCurrentEventManager()
	{
	}
}
