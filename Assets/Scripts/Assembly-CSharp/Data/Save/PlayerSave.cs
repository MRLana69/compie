using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using Missions;
using SYBO.Subway.Info;

namespace Data.Save
{
	public class PlayerSave : DataManager<PlayerSave>
	{
		[CompilerGenerated]
		private static Action m_highScoreChanged;

		[CompilerGenerated]
		private static Action<Stat, int> m_statChanged;

		public static int runsCompletedInCurrentMissionsSet
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentMissionSet
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentSkipForVideoMissionIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static DateTime currentSkipForVideoIndexSetAt
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime lastTimeMissionWasSkippedForVideo
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static bool hasSkippedMissionForVideoThisSet
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int missionSetCompletedCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int missionsVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int unreportedGames
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static DateTime unreportedGamesTimeStamp
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static int highScore => 0;

		public static int bragScoreThreshold { get; set; }

		public static Dictionary<AwardId, PersistentAwardProgress> awardsProgress
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static DateTime weeklyGiftUnlockTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static int completedRunCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentOutfitIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static Characters.CharacterId currentCharacterId
		{
			get
			{
				return Characters.CharacterId.slick;
			}
			set
			{
			}
		}

		public static Boards.BoardId currentBoardId
		{
			get
			{
				return Boards.BoardId.normal;
			}
			set
			{
			}
		}

		public static Boards.BoardId previousBoardId
		{
			get
			{
				return Boards.BoardId.normal;
			}
			set
			{
			}
		}

		public static Dictionary<AwardId, bool> awardIsNew
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<AwardId, bool> awardHasPayedOut
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool awardsFirstLoaded
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static event Action highScoreChanged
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

		public static event Action<Stat, int> statChanged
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

		public static bool HasSkippedMission(int index)
		{
			return false;
		}

		public static void ResetSkipMissions()
		{
		}

		public static void SetSkipMission(int index, bool skip)
		{
		}

		public static int GetCurrentMissionProgress(int index)
		{
			return 0;
		}

		public static int GetAchievementProgress(int index)
		{
			return 0;
		}

		public static void SetCurrentMissionProgress(int index, int value)
		{
		}

		public static void InitializeCurrentMissionProgress(int count)
		{
		}

		public static void LoadCurrentMissionProgress(int[] savedArray)
		{
		}

		public static void LoadAchievementProgress(int[] savedArray)
		{
		}

		public static void SetHighScore(int value)
		{
		}

		public static int GetTrophyAchievementProgressCount()
		{
			return 0;
		}

		public static void UnlockTrophy(Trophies.Trophy trophy)
		{
		}

		public static int GetStatValue(Stat stat)
		{
			return 0;
		}

		public static void SetStatValue(Stat stat, int value)
		{
		}

		private static void VerifyStateArrayLength(Stat stat)
		{
		}

		public static int GetMysteryBoxesOpened(MysteryBox.Type type)
		{
			return 0;
		}

		public static void IncrementMysteryBoxesOpened(MysteryBox.Type type)
		{
		}

		public static void MigrateMysteryBoxOpened(MysteryBox.Type type, int value)
		{
		}

		private static void ManualMysteryBoxMigrate()
		{
		}
	}
}
