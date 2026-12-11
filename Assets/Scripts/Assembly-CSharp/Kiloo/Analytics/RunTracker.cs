using System;
using System.Collections;
using Info;

namespace Kiloo.Analytics
{
	internal static class RunTracker
	{
		private static bool _initialized;

		private static bool _initialMenuScreenShown;

		private static float _runLengthInSeconds;

		private static IEnumerator _runLengthTracker;

		private static int _saveMeCountInRun;

		private static bool _hasUsedSaveMe;

		private static float? _runLengthUntilFirstSaveMe;

		private static int _baseScoreMultiplierAtStartOfRun;

		private static int _hoverboardCountInRun;

		private static bool _wasFirstMysteryBoxPicked;

		private static int _MBCount;

		private static float _firstMysteryBoxCollectedAfterSeconds;

		private static bool _runDidEnd;

		private static bool _runWasAborted;

		private static bool _isReadyToLog;

		private static IEnumerator _runEnded;

		public static void LogRunEndedData(Action<Event> onLogReady)
		{
		}

		private static IEnumerator RunEnded(Action<Event> onLogReady)
		{
			return null;
		}

		private static Event GetRunEndedData()
		{
			return null;
		}

		public static void Initialize()
		{
		}

		private static void OnGameStarted()
		{
		}

		private static void OnGameEnded()
		{
		}

		private static void OnRunEnded(bool playerWasAutoRevived)
		{
		}

		private static void OnMenuScreenShown()
		{
		}

		private static IEnumerator TrackRunLengthInSeconds()
		{
			return null;
		}

		private static void OnRevive()
		{
		}

		private static void OnPowerupTriggered(UpgradeType upgradeType)
		{
		}

		private static void OnMysteryOrSuperMysteryBoxPickup()
		{
		}
	}
}
