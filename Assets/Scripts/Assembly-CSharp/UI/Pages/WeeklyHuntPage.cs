using System.Collections.Generic;
using UI.Footer;
using UI.Generic;
using UI.Pages.WeeklyHuntPageInternal;
using UnityEngine;
using WeeklyHunt;

namespace UI.Pages
{
	public class WeeklyHuntPage : Page
	{
		[SerializeField]
		private List<WeekCell> _weekCellTabs;

		[SerializeField]
		private PageTop _topPrefab;

		[SerializeField]
		private GameObject _weeklyHuntIconPrefab;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private GameObject _questionmarkReward;

		[SerializeField]
		private UILabel _activeWeekGoalLabel;

		[SerializeField]
		private UILabel _rewardHeader;

		[SerializeField]
		private UILabel _prizeLabel;

		[SerializeField]
		private UISprite _activeWeekBgElement;

		[SerializeField]
		private UISprite _rewardBgElement;

		[SerializeField]
		private UISprite _completedSprite;

		[SerializeField]
		private UISprite _missedUiSprite;

		[SerializeField]
		private GameObject _activeProgressSlider;

		[SerializeField]
		private UISprite _activeProgressBg;

		[SerializeField]
		private UISprite _activeProgressFg;

		[SerializeField]
		private UILabel _activeProgressText;

		[SerializeField]
		private UIWidget _rewardSectionWidget;

		[SerializeField]
		private UIWidget _rewardObjectGuide;

		[SerializeField]
		private UISprite[] _beams;

		[SerializeField]
		private UISprite _glow;

		[SerializeField]
		private GameObject _presentPrefabBlue;

		[SerializeField]
		private GameObject _presentPrefabGreen;

		[SerializeField]
		private GameObject _presentPrefabRed;

		private PageTop _top;

		private TimerHelper _timer;

		private WeeklyHuntData.PrizePeriodId _currentPeriod;

		private GameObject _weeklyHuntRewardPrefab;

		private GameObject _weeklyHuntRewardGameObject;

		private Vector3 _rewardBaseRoationEuler;

		private Vector3 _animatedRewardRotationEuler;

		private float _currentRewardRotationDuration;

		private int _rewardRotationDirection;

		private const int DEFAULT_CHECKMARK_SIZE = 40;

		private const int MAX_CHECKMARK_SIZE = 100;

		private const int MIN_CHECKMARK_SIZE = 34;

		private const float DEFAULT_ASPECT = 1.5f;

		public override void Init(UIWidget pageGuideWidget)
		{
		}

		public override void Show()
		{
		}

		public override void Hide()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void RefreshPage()
		{
		}

		public override FooterButton.FooterPayload GetButtonPayload()
		{
			return null;
		}

		private void Update()
		{
		}

		private void RotateReward(Transform transformToRotate)
		{
		}

		private void SetupRewardObject()
		{
		}

		private void SetupDynamicTexts()
		{
		}

		private void SetupDynamicColors()
		{
		}

		private void SetupDynamicSprites()
		{
		}

		public void RefreshProgressBar(int currentItemAmount, int totalItemAmount)
		{
		}

		private void SetObjectVisibility(bool visible)
		{
		}

		private void RefreshTimerState()
		{
		}

		private void UpdateTabs()
		{
		}

		private void TabClicked(WeeklyHuntData.PrizePeriodId tabId)
		{
		}
	}
}
