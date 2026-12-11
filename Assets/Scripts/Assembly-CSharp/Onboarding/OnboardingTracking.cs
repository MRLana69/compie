using System.Collections.Generic;

namespace Onboarding
{
	public static class OnboardingTracking
	{
		public enum ScreenType
		{
			Gameover = 0,
			FrontScreen = 1
		}

		private const string PLAYER_PREF_ONBOARDING_GAMEOVER_LOG_KEY = "ShouldLogFrontScreenFlow";

		private const string PLAYER_PREF_ONBOARDING_FRONTSCREEN_LOG_KEY = "ShouldLogGameoverScreenFlow";

		private static List<string> listOfScreensAfterGameover;

		private static List<string> listOfScreensAfterFrontscreen;

		private const int LOG_LIMIT = 6;

		public static void LogScreenFlow(string screenName)
		{
		}

		private static bool IsTrackingActive()
		{
			return false;
		}

		private static bool IsTrackingActiveFor(ScreenType screenType)
		{
			return false;
		}

		private static void DisableOnboardingTracking(ScreenType screenType)
		{
		}

		public static void EnableOnboardingTracking(ScreenType screenType)
		{
		}

		private static void QueueOnboardingEvents(string screenName)
		{
		}

		private static void DispatchQueuedEventsIfNeeded(ScreenType screenType)
		{
		}

		private static void DispatchEvents(ScreenType screenType)
		{
		}

		private static bool LogLimitReached(ScreenType screenType)
		{
			return false;
		}

		public static void OnApplicationQuit()
		{
		}
	}
}
