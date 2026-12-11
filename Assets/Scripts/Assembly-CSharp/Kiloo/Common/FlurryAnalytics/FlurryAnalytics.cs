using System.Collections.Generic;
using Kiloo.Common.FlurryAnalytics.Internal;
using UnityEngine;

namespace Kiloo.Common.FlurryAnalytics
{
	public static class FlurryAnalytics
	{
		private static bool _initialized;

		private static IFlurryAnalyticsBridge _platformBridge;

		private static IFlurryAnalyticsBridge platformBridge => null;

		public static bool isSupportedOnPlatform => false;

		public static bool wasInitialized => false;

		public static void StartSession(string apiKey)
		{
		}

		public static void EndSession()
		{
		}

		public static void LogEvent(string eventName)
		{
		}

		public static void LogEventWithParams(string eventName, Dictionary<string, string> parameters)
		{
		}

		public static void LogTimedEvent(string eventName)
		{
		}

		public static void LogTimedEventWithParams(string eventName, Dictionary<string, string> parameters)
		{
		}

		public static void EndTimedEvent(string eventName)
		{
		}

		public static void LogPageView()
		{
		}

		public static void LogError(string errorId, string message, string errorClass)
		{
		}

		public static void SetUserId(string userId)
		{
		}

		public static void SetAge(int age)
		{
		}

		public static void SetGender(Gender gender)
		{
		}

		public static void SetContinueSessionMillis(long milliseconds)
		{
		}

		public static void SetCaptureUncaughtExceptions(bool value)
		{
		}

		private static void Log(string msg, Object context = null)
		{
		}

		private static void EnableNativeLogs(bool value)
		{
		}

		private static void LogError(string msg, Object context = null)
		{
		}
	}
}
