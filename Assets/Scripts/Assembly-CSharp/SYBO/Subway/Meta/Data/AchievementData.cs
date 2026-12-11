using System;
using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class AchievementData
	{
		private const byte None = 0;

		private const byte Facebook = 2;

		private const byte SingleRun = 4;

		private const byte TimeBased = 8;

		private const byte Trophy = 16;

		private const byte KeepProgress = 32;

		private const byte Exact = 64;

		public const string TrophySet1 = "TrophySet1";

		public const string TrophySet2 = "TrophySet2";

		public const string CoinsFromFriends = "CoinsFromFriends";

		public const string OwnCharacters = "OwnCharacters";

		public const string CompleteMissions = "CompleteMissions";

		public const string CompleteDailyInRow = "CompleteDailyInRow";

		public const string OwnBoards = "OwnBoards";

		public const string TopRunMedal = "TopRunMedal";

		public const string PickupPowerups = "PickupPowerups";

		public const string OwnOutfits = "OwnOutfits";

		public const string ScoreNoCoinsSingleRun = "ScoreNoCoinsSingleRun";

		public const string MissionsSingleRun = "MissionsSingleRun";

		public const string TopRunRank1 = "TopRunRank1";

		public const string SneakersActive = "SneakersActive";

		public const string PickupCoinsSingleRun = "PickupCoinsSingleRun";

		public const string PickupKeys = "PickupKeys";

		public const string OpenMysteryBoxes = "OpenMysteryBoxes";

		public const string TopRunBeatFriends = "TopRunBeatFriends";

		public const string ScoreNoDodgeSingleRun = "ScoreNoDodgeSingleRun";

		public const string WordysComplete = "WordysComplete";

		public const string WordysCompleteSingleEvent = "WordysCompleteSingleEvent";

		public const string Jackpots = "Jackpots";

		public const string OpenSuperMysteryBoxes = "OpenSuperMysteryBoxes";

		public const string TopRunRank0 = "TopRunRank0";

		public const string TopRunChampion = "TopRunChampion";

		public const string ScoreSingleLane = "ScoreSingleLane";

		public const string WatchAdForKeys = "WatchAdForKeys";

		public const string DailyChallengeClaim = "DailyChallengeClaim";

		public const string DailyChallengeComplete = "DailyChallengeComplete";

		[Required]
		public string Type;

		public int Attributes;

		[Required]
		public List<AchievementTierData> Tiers;

		public bool RequiresFacebook()
		{
			return false;
		}

		public bool IsSingleRun()
		{
			return false;
		}

		public bool IsTimeBased()
		{
			return false;
		}

		public bool IsTrophy()
		{
			return false;
		}

		public bool KeepsProgressBetweenTiers()
		{
			return false;
		}

		public bool IsTrackedExactly()
		{
			return false;
		}

		public bool Has(byte attribute)
		{
			return false;
		}
	}
}
