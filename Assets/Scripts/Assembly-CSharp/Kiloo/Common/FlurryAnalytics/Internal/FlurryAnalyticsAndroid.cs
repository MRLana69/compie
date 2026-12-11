using System.Collections.Generic;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.FlurryAnalytics.Internal
{
	internal class FlurryAnalyticsAndroid : IFlurryAnalyticsBridge
	{
		private static readonly IJsonSerializer _jsonConverter;

		private static FlurryAnalyticsAndroid _instance;

		private AndroidJavaClass _bridge;

		private static FlurryAnalyticsAndroid instance => null;

		private FlurryAnalyticsAndroid()
		{
		}

		public static FlurryAnalyticsAndroid CreatePlugin()
		{
			return null;
		}

		public void StartSession(string apiKey)
		{
		}

		public void EndSession()
		{
		}

		public void LogEvent(string eventName)
		{
		}

		public void LogEventWithParams(string eventName, Dictionary<string, string> parameters)
		{
		}

		public void LogTimedEvent(string eventName)
		{
		}

		public void LogTimedEventWithParams(string eventName, Dictionary<string, string> parameters)
		{
		}

		public void EndTimedEvent(string eventName)
		{
		}

		public void LogPageView()
		{
		}

		public void LogError(string errorId, string message, string errorClass)
		{
		}

		public void SetUserId(string userId)
		{
		}

		public void SetAge(int age)
		{
		}

		public void SetGender(Gender gender)
		{
		}

		public void SetContinueSessionMillis(long milliseconds)
		{
		}

		public void SetCaptureUncaughtExceptions(bool value)
		{
		}

		public void SetDebugLogsEnabled(bool value)
		{
		}
	}
}
