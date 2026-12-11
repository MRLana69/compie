using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using SYBO.Subway.Characters;
using UI.Pages.MissionsPageInternal;
using UnityEngine;

namespace Missions
{
	public class MissionsManager
	{
		public enum VideoButtonTrackingState
		{
			NotSet = 0,
			Fill = 1,
			NoFill = 2,
			Cooldown = 3,
			AlreadyUsedForSet = 4
		}

		public delegate void MissionSetCompleteHandler();

		public delegate void MissionCompleteHandler(string msg, int missionIndex);

		public delegate void MissionProgressHandler(int missionIndex, float progressFactor);

		private int _currentMissionTemplateSetLoaded;

		private MissionTemplate[] _templates;

		private const int MISSION_COUNT_IN_SET = 3;

		private const string OS_SKIP_WITH_VIDEO_COOLDOWN_VALUE_KEY = "mission_skip_with_video_cooldown_seconds";

		private int _defaultSkipWithVideoCooldownSeconds;

		private int _defaultMissionIndexUpdateInterval;

		private const string OS_MISSION_INDEX_UPDATE_INTERVAL = "mission_skip_with_video_index_update_interval_seconds";

		public Action<bool, int> OnMissionSkipped;

		private int[] _currentRunProgress;

		private int _currentMissionSetLoaded;

		private Mission[] _combinedArray;

		private Mission[][] _missions;

		private static MissionsManager _instance;

		[CompilerGenerated]
		private static MissionSetCompleteHandler m_onMissionSetComplete;

		[CompilerGenerated]
		private static MissionCompleteHandler m_onMissionComplete;

		[CompilerGenerated]
		private MissionProgressHandler m_onMissionProgressed;

		public VideoButtonTrackingState videoButtonState { get; private set; }

		[NotNull]
		private MissionTemplate[] templates => null;

		public bool inRun
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private Mission[] combinedArray => null;

		public int currentMissionSet
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private Mission[][] missions => null;

		public int missionSetCount => 0;

		public int missionSetStoryCount => 0;

		public static MissionsManager Instance => null;

		public static event MissionSetCompleteHandler onMissionSetComplete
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

		public static event MissionCompleteHandler onMissionComplete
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

		public event MissionProgressHandler onMissionProgressed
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

		private MissionsManager()
		{
		}

		public void InitCurrentMissionSet(int missionSet, int missionCount, bool resetProgress)
		{
		}

		private void DetermineNewSkipForVideoMissionIndex()
		{
		}

		public bool CanThisMissionSkipWithVideo(MissionCell.MissionCellPayload payload)
		{
			return false;
		}

		private bool MissionIndexNeedsUpdating()
		{
			return false;
		}

		private void LogMissionSetRuns()
		{
		}

		public void SkipMission(int missionNumber, bool skippedWithVideo)
		{
		}

		private void Complete(int index, float completedFactor = 1f, bool sendEvenIfInRun = false)
		{
		}

		public void RemoveProgressForThis(MissionTarget myTask)
		{
		}

		private void CheckAllCompleteAndIncrement()
		{
		}

		private void OverWriteAchievementsProgress(MissionTarget myTask, int value)
		{
		}

		private void ResetProgressForMissionIndex(int questIndex)
		{
		}

		private void ApplyChangesForVersion(int versionNumber)
		{
		}

		private void ApplyChangesToProgressIfNecessary()
		{
		}

		public void OnChangeIsCharacterOnGround(Character character)
		{
		}

		private void SyncAchievements()
		{
		}

		public bool IsMissionTargetActive(MissionTarget target)
		{
			return false;
		}

		private static int ApplyCoinDoublers(int value)
		{
			return 0;
		}

		private static bool IsOneOf(MissionTarget needle, params MissionTarget[] haystack)
		{
			return false;
		}

		public void PlayerDidThis(MissionTarget myTask, int value = 1, int missionToIgnore = -1)
		{
		}

		public MissionInfo[] GetMissionInfo()
		{
			return null;
		}

		public MissionInfo GetMissionInfo(int missionNumber)
		{
			return default;
		}

		private void GetMissionInfo(int missionNumber, ref MissionInfo info)
		{
		}

		public MissionInfo[] GetNextMissionInfos()
		{
			return null;
		}

		private void TestGoToMissionSum(int mission)
		{
		}

		public int GetNumberOfBasicMission()
		{
			return 0;
		}

		private void SetupDefaultMissionSetIfNeeded()
		{
		}

		public static AdLocationInfo GetCurrentLocationInfo(bool isInGame)
		{
			return null;
		}

		private static void ValidateMissions()
		{
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
