using System;
using System.Collections;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MissionStatusOverview : TabbedPanel
	{
		private const string TitleKey = "ui.missions.set_format";

		private const string SubTitleKey = "ui.missions.increase_multiplier";

		private const string SubTitleBonusKey = "ui.missions.get_bonus_reward";

		private const string ScoreMultiplierKey = "ui.shortTexts.increaseMultiplierTip";

		[SerializeField]
		private bool _showInfoPopup;

		[SerializeField]
		private bool _showFlyingMultiplier;

		[SerializeField]
		private bool _showRewardFlow;

		[SerializeField]
		private bool _showSetTransition;

		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private TextMeshProLocalized _currentMultiplierText;

		[SerializeField]
		private TextMeshProLocalized _subTitleText;

		[SerializeField]
		private GameObject _scoreMultiplierIconRoot;

		[SerializeField]
		private ModularRewardWidget _bonusRewardWidget;

		[SerializeField]
		private MissionDisplayWidget[] _missionDisplays;

		[SerializeField]
		private SYBOButton _infoButton;

		[SerializeField]
		private FTUEPopupItem _ftueMissionsItem;

		[SerializeField]
		private GameObject _inputBlocker;

		[SerializeField]
		private SharedFeaturePlacementType _placementType;

		private ActiveMissionsSnapshot _missionsStateSnapshot;

		private MissionsManager _missionsManager;

		private LocalizationManager _localizationManager;

		private int _maxMissionSet;

		private bool _isProgressClaimed;

		private bool _isSetUpdated;

		private readonly UIFeedbackQueue _feedbackQueue;

		public Action OnFeedbackDone;

		public Action OnFeedbackStarted;

		private bool _isFeedbackQueueExecuting;

		private Coroutine _doShowCoroutine;

		public GameObject InputBlocker => null;

		private void Awake()
		{
		}

		private void Prepare()
		{
		}

		private void Process()
		{
		}

		private void Init()
		{
		}

		private void ProcessState()
		{
		}

		private void PrepareUIFeedback()
		{
		}

		private void ExecuteFeedback()
		{
		}

		private void HandleFeedbackDone()
		{
		}

		private void HandleOnBoardingShown()
		{
		}

		private void InitDisplay()
		{
		}

		public override void RefreshPanel()
		{
		}

		private void UpdateHeader(int missionSet)
		{
		}

		private bool ShouldShowOnBoarding()
		{
			return false;
		}

		private bool ShouldShowFlyingScore()
		{
			return false;
		}

		private bool ShouldShowSetTransition()
		{
			return false;
		}

		private bool ShouldShowRewardFlow()
		{
			return false;
		}

		private void HandleShowInfoPopup()
		{
		}

		public void PrepareHide()
		{
		}

		public override void UpdatePanel()
		{
		}

		private void KillCoroutine()
		{
		}

		private IEnumerator DoShow()
		{
			return null;
		}
	}
}
