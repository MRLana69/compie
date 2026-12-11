using System;
using UnityEngine;

namespace Unity.Notifications.Android;

public struct AndroidNotification
{
	private Color m_Color;

	private TimeSpan m_RepeatInterval;

	private DateTime m_CustomTimestamp;

	public string Title { get; set; }

	public string Text { get; set; }

	public string SmallIcon { get; set; }

	public DateTime FireTime { get; set; }

	public TimeSpan? RepeatInterval
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string LargeIcon { get; set; }

	public NotificationStyle Style { get; set; }

	public Color? Color
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Number { get; set; }

	public bool ShouldAutoCancel { get; set; }

	public bool UsesStopwatch { get; set; }

	public string Group { get; set; }

	public bool GroupSummary { get; set; }

	public GroupAlertBehaviours GroupAlertBehaviour { get; set; }

	public string SortKey { get; set; }

	public string IntentData { get; set; }

	public bool ShowTimestamp { get; set; }

	public DateTime CustomTimestamp
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal bool ShowCustomTimestamp { get; set; }
}
