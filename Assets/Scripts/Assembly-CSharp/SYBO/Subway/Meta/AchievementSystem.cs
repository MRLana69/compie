using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.Meta
{
	[EasyScriptableObject]
	public class AchievementSystem : ScriptableObjectSystem
	{
		public enum AchievementSaveOption
		{
			SkipSave = 0,
			AlwaysSave = 1,
			SaveIfComplete = 2
		}

		private const string TopRunChampionAchievementBracket = "champion";

		private const string TopRunRank0AchievementBracket = "diamond";

		private const string TopRunRank1AchievementBracket = "gold";

		private const string TopRunRankNoMedalAchievementBracket = "none";

		[SerializeField]
		private EventChannel _runStarted;

		[SerializeField]
		private EventChannel _sneakersEnabled;

		[SerializeField]
		private EventChannel _sneakersDisabled;

		[SerializeField]
		private EventChannelAchievement _achievementCompleteEvent;

		[SerializeField]
		private EventChannel _gameEndedRunEvent;

		[SerializeField]
		private BoolVariable _isInPlayState;

		private readonly Dictionary<string, Achievement> _achievements;

		private float _sneakerTimer;

		private MissionTargetHelper _missionTargetHelper;

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		private void HandleAchievementsUpdated()
		{
		}

		private void InitializeAchievementState()
		{
		}

		private void HandleRunStarted()
		{
		}

		private void HandleOnRunEnded()
		{
		}

		private void HandleDailyVideoWatched()
		{
		}

		private void HandleSneakersEnabled()
		{
		}

		private void HandleSneakersDisabled()
		{
		}

		private void HandleTrophiesUpdated(ModelBase model)
		{
		}

		private void HandleMissionComplete(MissionEntry activeMission)
		{
		}

		private void HandleMissionTargetUpdate(MissionTarget target, int amount)
		{
		}

		private void HandleMissionTargetReset(MissionTarget target)
		{
		}

		private void HandleCharacterHuntComplete()
		{
		}

		private void HandleWordHuntCompleted()
		{
		}

		private void HandleCollectTopRunReward(string bracketId)
		{
		}

		private void HandleCharacterAquired(CharacterOutfitIdentifier outfit, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void HandleOutfitAquired(CharacterOutfitIdentifier outfit, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void HandleBoardAquired(BoardUpgradeIdentifier boardUpgradeIdentifier, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void HandleMysteryBoxOpened()
		{
		}

		private void HandleSuperMysteryBoxOpened()
		{
		}

		private void HandleJackpotAquired()
		{
		}

		private void HandleCollectedCoinsFromFriends(int amount)
		{
		}

		private void ResetAchievementProgress(string achievementType)
		{
		}

		public void UpdateAchievementProgress(string achievementType, int amount, bool setProgress = false, AchievementSaveOption saveOption = AchievementSaveOption.SkipSave)
		{
		}

		public Achievement TryGetAchievement(string achievementType)
		{
			return null;
		}
	}
}
