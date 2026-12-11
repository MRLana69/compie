using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class EndRunSlice : TabbedSlice
	{
		[SerializeField]
		private EndRunSequence _endRunSequence;

		[SerializeField]
		private EndRunInterstitialsControl _interstitialControl;

		[SerializeField]
		private MenuCharacter _menuCharacterPrefab;

		[SerializeField]
		private Transform _menuCharacterRoot;

		[SerializeField]
		private Transform _characterEyeFocusPoint;

		[SerializeField]
		private ConnectSocialProviderWidget _facebookWidget;

		[SerializeField]
		private EndRunBanner _lowerBanner;

		[SerializeField]
		private TopRunPanel _topRunTab;

		[SerializeField]
		private LeaderboardsPanel _leaderboardsTab;

		[SerializeField]
		private GameObject _groupLeaderboardRoot;

		[SerializeField]
		private GameObject _inputBlocker;

		[SerializeField]
		private ChallengeHeaderWidget _challengeHeaderWidget;

		[SerializeField]
		private bool _characterEventActive;

		[SerializeField]
		private SYBOButton _homeButton;

		[SerializeField]
		private SYBOButton _playButton;

		[SerializeField]
		private SYBOButton _boostsButton;

		[SerializeField]
		private SYBOButton _continueButton;

		[SerializeField]
		private SYBOButton _visitCityHomeButton;

		[SerializeField]
		private SYBOButton _visitCityPlayButton;

		[SerializeField]
		private SYBOButton _visitCityExpiredButton;

		[SerializeField]
		private TextMeshProLocalized _travelTimeLeftText;

		[SerializeField]
		private TextMeshProLocalized _travelTimeExpiredText;

		private PopupCollection _eligiblePopups;

		private bool _promptMissionSetCompeted;

		private MenuCharacter _menuCharacter;

		private CharacterInfo _runCharacter;

		private UIFeedbackQueue _feedbackQueue;

		private ActiveMissionsSnapshot _missionsStateSnapshot;

		private MissionsManager _missionsManager;

		private ChallengeManager _challengeManager;

		public override void PrepareShow()
		{
		}

		private bool ShouldShowMissionsOverlay()
		{
			return false;
		}

		private bool ShouldShowFlyingScore()
		{
			return false;
		}

		private bool ShouldShowRewardFlow()
		{
			return false;
		}

		private void ProcessFeedback()
		{
		}

		private void ExecuteFeedback()
		{
		}

		public bool IsShowingFeedback()
		{
			return false;
		}

		private void UpdateControls()
		{
		}

		private void HandleTryToTravel()
		{
		}

		private void HandleLoadCitySuccess()
		{
		}

		private void HandleFeedbackDone()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void UpdateContext()
		{
		}

		private void RefreshFacebookWidget()
		{
		}

		private void ShowCharacter()
		{
		}

		private void SetCharacterEventStatus(bool forceActive)
		{
		}

		public void QuitButton_OnClicked()
		{
		}

		private void BoosterButton_OnClicked()
		{
		}

		public bool CanLeave()
		{
			return false;
		}

		private void PlayButton_OnClicked()
		{
		}

		private void HandleSelectCrew(ChallengeInstanceData challengeInstance)
		{
		}

		private void OnPopupClosed()
		{
		}

		private void ReRunInterstitialCheck()
		{
		}

		private void OnReRunAdClosed()
		{
		}

		private void StartRunChallenge()
		{
		}

		private void StartRun()
		{
		}

		private void OnCharacterLoaded(bool success)
		{
		}
	}
}
