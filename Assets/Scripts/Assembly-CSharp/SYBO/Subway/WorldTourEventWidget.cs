using System;
using System.Collections.Generic;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class WorldTourEventWidget : MonoBehaviour
	{
		private const string HighScoreKey = "ui.run.highScore";

		private const string TotalScoreKey = "ui.challenge.totalScore";

		private const string ChallengeLockedKey = "ui.challenge.access_locked";

		private const string ChallengeHowToPlayKey = "ui.event_info_popup.how_to_play";

		private const string ChallengeStageGatedKey = "ui.challengeCity.stage_ready";

		[SerializeField]
		private WorldTourWidgetColorReceiver _colorReceiver;

		[SerializeField]
		private GameObject _commonVisuals;

		[SerializeField]
		private List<StateVisualsMap> _stateVisuals;

		[SerializeField]
		private List<BreadcrumbNotificationNode> _notificationNodes;

		[SerializeField]
		private TextMeshProLocalized _tittleText;

		[SerializeField]
		private TextMeshProLocalized _subTitleText;

		[SerializeField]
		private ImageLoader _challengeImageLoader;

		[SerializeField]
		private UITimeIndicator _timer;

		[SerializeField]
		private GameObject _buttonsGroupRoot;

		[SerializeField]
		private TextMeshProLocalized _unlockText;

		[SerializeField]
		private TMP_Text _unlockValueText;

		[SerializeField]
		private SYBOButton _offersButton;

		[SerializeField]
		private SYBOButton _missionsButton;

		[SerializeField]
		private SYBOButton _infoButton;

		[SerializeField]
		private List<ModularRewardWidget> _rewardWidgets;

		[SerializeField]
		private TMP_Text _tierCountText;

		[SerializeField]
		private GameObject _regularRewardsContainerRoot;

		[SerializeField]
		private GameObject _finalRewardContainerRoot;

		[SerializeField]
		private ModularRewardWidget _finalRewardWidget;

		[SerializeField]
		private TextMeshProLocalized _finalRewardText;

		[SerializeField]
		private GameObject _statsTableRoot;

		[SerializeField]
		private TextMeshProLocalized _statsTitleText;

		[SerializeField]
		private TMP_Text _scoreText;

		[SerializeField]
		private TextMeshProLocalized _stageGatedText;

		[SerializeField]
		private UITimeUpdater _stageGatedTime;

		[SerializeField]
		private SYBOButton _viewButton;

		[SerializeField]
		private GameObject _viewSingleOptionVisuals;

		[SerializeField]
		private GameObject _viewMultipleOptionVisuals;

		[SerializeField]
		private SYBOButton _claimButton;

		[SerializeField]
		private SYBOButton _joinButton;

		[SerializeField]
		private ChallengeTravelWidget _travelWidget;

		private EventState _state;

		private ChallengeInstanceData _challengeInstance;

		private ChallengeUIData _uiData;

		private ChallengeManager _challengeManager;

		private bool _challengeOpened;

		private Action _onActionCallback;

		private ChallengeStateInfo _stateInfo;

		public void Initialize(ChallengeInstanceData challengeInstance, Action onActionCallback = null)
		{
		}

		private void HandleChallengeGroupUpdated(ChallengeInstanceData instanceData)
		{
		}

		private void UpdateNotifications()
		{
		}

		private void UpdateNotification(BreadcrumbNotificationNode node)
		{
		}

		private void Refresh(string id = null, RewardState rewardState = RewardState.Locked)
		{
		}

		private EventState UpdateState()
		{
			return EventState.Locked;
		}

		private void UpdateDefault()
		{
		}

		private void UpdateVisuals()
		{
		}

		private void HideAllContainers()
		{
		}

		private void RemoveButtonListeners()
		{
		}

		private void UpdateCommon()
		{
		}

		private void ShowTimer()
		{
		}

		private void SetSubTitle()
		{
		}

		private void UpdateLockedState()
		{
		}

		private void UpdateStageGatedState()
		{
		}

		private void TimeExpired()
		{
		}

		private void UpdateButtonGroup()
		{
		}

		private void UpdateScore()
		{
		}

		private void UpdateRewards()
		{
		}

		private string GetLocalizedTitle()
		{
			return null;
		}

		private void HandleOnClickMissions()
		{
		}

		private void HandleOnClickOffers()
		{
		}

		private void HandleOnClickView()
		{
		}

		private void ChallengeOpened(bool open)
		{
		}

		private void HandleOnClickInfo()
		{
		}

		private void OnEliteChallengeJoined(ChallengeInstanceData instanceData)
		{
		}

		private void OnUpdateChallengeNotifications()
		{
		}

		private void DoFullRefresh()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
