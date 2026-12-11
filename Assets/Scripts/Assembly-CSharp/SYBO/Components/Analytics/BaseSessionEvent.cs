using System;
using UnityEngine;

namespace SYBO.Components.Analytics
{
	public abstract class BaseSessionEvent : AnalyticsEvent
	{
		[SerializeField]
		protected int _sessionID;

		[SerializeField]
		protected int _sessionDelta;

		[SerializeField]
		protected int _sessionEventID;

		public static Func<int> GetSessionID;

		public static Func<int> GetSessionDelta;

		public static Func<int> GetIncrementedSessionEventNumber;

		public static Func<string> GetDeviceID;

		public static Func<string> GetOperatingSystem;

		public static Func<string> GetDeviceModel;

		public static Func<string> GetISOThreeLetterLanguageCode;

		public int SessionId => 0;

		public int SessionDelta => 0;

		public int SessionEventId => 0;

		public BaseSessionEvent()
		{
		}

		protected BaseSessionEvent(DateTime eventTime, int sessionDelta)
		{
		}

		protected BaseSessionEvent(bool initializeValues)
		{
		}

		protected BaseSessionEvent(bool initializeValues, DateTime eventTime, int sessionDelta)
		{
		}

		private void InitializeCommon()
		{
		}

		private static string GetDeviceIDDefault()
		{
			return null;
		}

		private static string GetDeviceModelDefault()
		{
			return null;
		}

		private static string GetOperatingSystemDefault()
		{
			return null;
		}

		private static string GetISOThreeLetterLanguageCodeDefault()
		{
			return null;
		}
	}
}
