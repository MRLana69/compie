using SYBO.Auth.Meta;
using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway.Analytics
{
	[EasyScriptableObject]
	public class AnalyticsEventController : ScriptableObject
	{
		private const string DefaultId = "default";

		[SerializeField]
		private AnalyticsHelper _helper;

		[SerializeField]
		private BoolVariable _isInPlaystate;

		[SerializeField]
		private EventChannel _gameStartedEvent;

		[SerializeField]
		private EventChannel _characterStumbleEvent;

		[SerializeField]
		private EventChannel _characterStumbleTwiceEvent;

		[SerializeField]
		private EventChannel _characterHitEvent;

		[SerializeField]
		private EventChannel _characterHitByMovingTrainEvent;

		[SerializeField]
		private EventChannel _playerQuitRunEvent;

		[SerializeField]
		private EventChannel _wordHuntLetterPickedUp;

		[SerializeField]
		private BoxOpenedEventChannel _boxOpenedEvent;

		[SerializeField]
		private EventChannel _hoverboardUsedEvent;

		[SerializeField]
		private EventChannel _hoverboardHitEvent;

		[SerializeField]
		private EventChannel _headstartsUsedEvent;

		[SerializeField]
		private EventChannel _scoreBoosterUsedEvent;

		[SerializeField]
		private EventChannel _tokenCollectedEvent;

		[SerializeField]
		private EventChannel _keyCollectedEvent;

		[SerializeField]
		private EventChannelInt _coinsCollectedEvent;

		[SerializeField]
		private EventChannel _boxCollectedEvent;

		private GameStartedEvent _gameStartedAnalyticsEvent;

		private RunFinishedEvent _runFinishedAnalyticsEvent;

		private ReviveOfferedEvent _reviveOfferedAnalyticsEvent;

		private PromoCodeRedeemedEvent _promoCodeRedeemedAnalyticsEvent;

		private CurrencySpentEvent _currencySpentAnalyticsEvent;

		private PermanentlyUnlockedEvent _permanentlyUnlockedEvent;

		private CurrencyReceivedEvent _currencyReceivedAnalyticsEvent;

		private BoxOpenedEvent _boxOpenendAnalyticsEvent;

		private SocialProviderLinkEvent _socialProviderLinkAnalyticsEvent;

		private MissionCompletedEvent _missionCompletedAnalyticsEvent;

		private SeasonHuntRewardClaimedEvent _seasonHuntRewardClaimedAnalyticsEvent;

		private SeasonHuntRewardUnlockedEvent _seasonHuntRewardUnlockedEvent;

		public void Initialize()
		{
		}

		private void HandleApplicationQuit()
		{
		}

		private void OnDestroy()
		{
		}

		private void HandleGameStarted()
		{
		}

		private void HandleRunFinished(RunEndedReason reason)
		{
		}

		private void NotifyOfReviveChoice(ReviveChoiceInfo choiceInfo, bool actualRevive)
		{
		}

		private void NotifyRevivePurchasedWithKeys(int cost)
		{
		}

		private int GetCurrencyBalance(CurrencyType currency)
		{
			return 0;
		}

		private void HandleSocialProviderAccountLinked(AuthProvider id)
		{
		}

		private void HandleSocialProviderAccountUnlinked(AuthProvider id)
		{
		}

		private void HandleSocialProviderLinkError(AuthProvider id)
		{
		}

		private void HandleCurrencySpent(ProductData productData)
		{
		}

		private void HandleBoardPermanentlyUnlocked(BoardUpgradeIdentifier identifier, RewardOrigin origin)
		{
		}

		private void HandleCharacterPermanentlyUnlocked(CharacterOutfitIdentifier identifier, RewardOrigin origin)
		{
		}

		private void HandleUpgradePermanentlyUnlocked(string itemId, int level, RewardOrigin origin)
		{
		}

		private void HandleBoxOpened(BoxOpenedEventData e)
		{
		}

		private void HandleCurrencyReceived(Currency currency, int amount, RewardOrigin origin)
		{
		}

		private void TrackCurrencyReceived(CurrencyType type, int amount, RewardOrigin origin)
		{
		}

		private void HandleProfileLoaded(ProfileModel model)
		{
		}

		private void HandleMissionCompleted(MissionEntry mission)
		{
		}

		private void HandleMissionPurchased(MissionEntry mission)
		{
		}

		private void HandleSeasonHuntRewardClaimed(SeasonHuntTier tier)
		{
		}

		private void HandleSeasonHuntRewardUnlocked(SeasonHuntTier tier)
		{
		}

		private void HandleSeasonHuntTierSkipped(SeasonHuntTier skippedTier, Currency skipCost)
		{
		}

		private void HandleCooldownSkipped(string itemId, Currency skipCost)
		{
		}

		private void HandleCodeRedeemed(string code)
		{
		}

		private void HandleEliteChallengeRewardUnlocked(ChallengeInstanceData challengeInstance)
		{
		}

		private void HandleEliteChallengeRewardClaimed(ChallengeInstanceData challengeInstance, RewardTierData tier, int tierIndex)
		{
		}

		private void HandleChallengeStartedFirstTime(ChallengeInstanceData challengeInstance)
		{
		}

		private void HandleChallengeRewardUnlocked(ChallengeInstanceData challengeInstance, RewardTierData tier, int tierIndex)
		{
		}

		private void HandleChallengeRewardClaimed(ChallengeInstanceData challengeInstance, RewardTierData tier, int tierIndex)
		{
		}

		private void HandleMissionUnlocked(MissionEntry mission)
		{
		}

		private void HandleMissionClaimed(MissionEntry mission, SharedFeaturePlacementType placementType = SharedFeaturePlacementType.MissionMenu)
		{
		}
	}
}
