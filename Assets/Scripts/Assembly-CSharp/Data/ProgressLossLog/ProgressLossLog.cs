using System.Collections;
using AppRefresh;
using Data.Save;
using UnityEngine;

namespace Data.ProgressLossLog
{
	public static class ProgressLossLog
	{
		private const string PROGRESS_KEY = "ProgressChecker_progress_score";

		private const string CLOUD_SAVE_STATE = "ProgressCheck_oldCloudState";

		private const int MINIMUM_SCORE_THRESHOLD = 2;

		private static bool _corruptedSave;

		private static bool _appRefreshed;

		private static bool _didAccountSwitch;

		private static string _migrationDone;

		private static bool _routineInProgress;

		private static int currentProgressScore => 0;

		public static void Init()
		{
		}

		private static void OnSaveMigrated(bool firstTime, bool remigrated)
		{
		}

		private static IEnumerator LogToFlurryRoutine(string oldCloudState, int savedProgressScore)
		{
			return null;
		}

		private static void CheckForLostProgress()
		{
		}

		private static void SetProgressScore()
		{
		}

		private static void ResetState()
		{
		}

		private static void OnAccountSwitch()
		{
		}

		private static void OnSaveComplete()
		{
		}

		private static void OnAppRefresh(RefreshType refreshType)
		{
		}

		private static void OnProgressCorrupted(DataCorruptionType corruptionType)
		{
		}

		private static void Log(string msg, Object obj = null)
		{
		}
	}
}
