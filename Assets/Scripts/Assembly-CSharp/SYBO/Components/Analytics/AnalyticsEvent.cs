using System;
using UnityEngine;

namespace SYBO.Components.Analytics
{
	public abstract class AnalyticsEvent
	{
		[SerializeField]
		protected string _userID;

		[SerializeField]
		protected string _eventID;

		[SerializeField]
		protected string _gameVersion;

		[SerializeField]
		private string _eventTime;

		public static Func<string> GetGameVersion;

		public static Func<DateTime> GetDeviceStartupTime;

		public static Func<string> GetUserID;

		public static Func<float> GetSamplingKey;

		public string UserId => null;

		public string EventId => null;

		public string GameVersion => null;

		public string EventTime => null;

		public abstract string EventName { get; }

		public AnalyticsEvent()
		{
		}

		protected AnalyticsEvent(bool initializeValues)
		{
		}

		protected AnalyticsEvent(bool initializeValues, DateTime eventTime)
		{
		}

		public static DateTime GetEventTime()
		{
			return default;
		}

		public static string GetTimeText(DateTime time)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
