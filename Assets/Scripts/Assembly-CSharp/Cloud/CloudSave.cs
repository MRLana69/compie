using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Cloud.Internal;
using Data.Save;
using Kiloo.Common.Backend;
using Kiloo.Common.Backend.Authentication;
using Kiloo.Common.Backend.Cloud;
using Kiloo.Common.Serialization;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Cloud
{
	public static class CloudSave
	{
		private const string DEFAULT_CLOUD_BASE_URL = "https://cloudsave2-subwaysurfers.kiloo-games.com/";

		private const string ONLINESETTINGS_CLOUD_URL_KEY = "cloudsave_url";

		private const int DEFAULT_DATA_VERSION = 0;

		private const bool USE_SIMULATED_SERVER_IN_EDITOR = true;

		private const string CLOUD_SAVE_DISABLED_KEY = "cloudsave_disabled";

		private const string CLOUD_SAVE_APP_RESUME_TIME_INTERVAL_KEY = "cloudsave_app_resume_interval";

		private const int CLOUD_SAVE_APP_RESUME_INTERVAL_DEFAULT = 3600;

		private const bool CLOUD_SAVE_DISABLED_DEFAULT = false;

		private static int _dataVersion;

		private static CloudSaveState _state;

		private static CloudSaveErrorState _errorState;

		private static ICloudServer _cloudServer;

		private static CloudWorkingCopy _workingCopy;

		private static CloudSaveConflictResolver _conflictResolver;

		private static KilooSerializer _serializer;

		private static IInstallationInfo _installationInfo;

		private static SafeFileSystem _userFileSystem;

		private static SafeFileSystem _cloudFileSystem;

		private static bool _mayQueueCelebration;

		[CompilerGenerated]
		private static Action m_stateChanged;

		[CompilerGenerated]
		private static Action m_onCloudSaveDisabled;

		[CompilerGenerated]
		private static Action m_onCloudSaveUpdateStart;

		[CompilerGenerated]
		private static Action m_onCloudSaveRestored;

		public static CloudSaveState state
		{
			get
			{
				return CloudSaveState.Inactive;
			}
			private set
			{
			}
		}

		public static CloudSaveErrorState errorState
		{
			get
			{
				return CloudSaveErrorState.Offline;
			}
			private set
			{
			}
		}

		public static CloudSaveConflictResolver conflictResolver => null;

		private static bool workingCopyCreated => false;

		public static bool useSimulatedServer => false;

		public static string userName => null;

		public static bool isAvailable { get; private set; }

		public static int appResumeTimeInterval => 0;

		public static bool initializedAtStartup { get; private set; }

		public static bool loginRoutineInProgress { get; private set; }

		public static bool appResumeRoutineInProgress { get; private set; }

		public static bool operationInProgress => false;

		public static event Action stateChanged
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

		public static event Action onCloudSaveDisabled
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

		public static event Action onCloudSaveUpdateStart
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

		public static event Action onCloudSaveRestored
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

		static CloudSave()
		{
		}

		public static IEnumerator StartUpRoutine()
		{
			return null;
		}

		public static IEnumerator LoginRoutine(Action onUpdateFinished = null, bool skipAuthenticate = false)
		{
			return null;
		}

		private static void CreateWorkingCopy()
		{
		}

		public static void OnSaveGameCorrupted(DataCorruptionType corruptionType)
		{
		}

		private static void Init()
		{
		}

		private static int GetDataVersion()
		{
			return 0;
		}

		private static ICloudServer CreateServer(string url, IKilooAuth kilooAuth, IBsonSerializer serializer)
		{
			return null;
		}

		public static void Commit()
		{
		}

		private static IEnumerator CommitAsync()
		{
			return null;
		}

		private static bool PrepareCommit()
		{
			return false;
		}

		private static Coroutine Peek()
		{
			return null;
		}

		public static IEnumerator Peek_Routine()
		{
			return null;
		}

		public static void StartAppResume()
		{
		}

		private static IEnumerator AppResumeRoutine()
		{
			return null;
		}

		private static bool CanStartAppResumeRoutine()
		{
			return false;
		}

		public static Coroutine UpdateAsync(Action onFinished = null)
		{
			return null;
		}

		private static IEnumerator Update_Routine(Action onFinished = null)
		{
			return null;
		}

		private static IEnumerator StartRefreshIfRequired(Action onFinished = null)
		{
			return null;
		}

		private static bool IsLocalProfileAllowedToAutoResolve()
		{
			return false;
		}

		private static string PutInSecondBucket(TimeSpan span)
		{
			return null;
		}

		private static void OnProccessUnsuccessful()
		{
		}

		private static void EnableAndInit()
		{
		}

		public static void Disable(bool optedOut = false)
		{
		}

		private static void RefreshState(bool calledFromInit = false)
		{
		}

		private static string GetSaveDir()
		{
			return null;
		}

		private static string GetCloudFilePath()
		{
			return null;
		}

		private static void OnItemUpdated(object sender, CloudItemUpdatedArgs cloudItemUpdatedArgs)
		{
		}

		public static ICloudUserData MakeUserData()
		{
			return null;
		}

		public static ICloudUserData MakeNewUserData()
		{
			return null;
		}

		public static ICloudUserData DEBUG_MakeUserData()
		{
			return null;
		}

		private static void HandleAccountMismatch()
		{
		}

		private static void SetUserDataIfChanged(this CloudWorkingCopy workingCopy, string file, ICloudUserData userData)
		{
		}

		private static void SetStateActiveAndQueueCelebrationIfNeeded()
		{
		}

		private static void Log(string msg, UnityEngine.Object obj = null)
		{
		}

		private static void LogError(string msg, UnityEngine.Object obj = null)
		{
		}
	}
}
