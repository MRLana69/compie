using System.Collections.Generic;
using UI.Footer;
using UI.Generic;
using UI.Generic.Layout;
using UI.Pages.DailyChallengePageInternal;
using UnityEngine;

namespace UI.Pages
{
	public class DailyChallengePage : Page
	{
		[SerializeField]
		private PageTop _topPrefab;

		[SerializeField]
		private GameObject _iconPrefab;

		[SerializeField]
		private UIWidget _scalingElement;

		private PageTop _top;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _rewardGuide;

		[SerializeField]
		private GameObject _superMysteryBoxPrefab;

		[SerializeField]
		private Layout _dayParent;

		[SerializeField]
		private RegularDayHelper _dayPrefab;

		[SerializeField]
		private FinalDayHelper _finalDay;

		private List<UI.Pages.DailyChallengePageInternal.DayHelper> _dayHelpers;

		private TimerHelper _timer;

		private GameObject _superMysteryBoxObject;

		private Vector3 _rotationFrom;

		private Vector3 _rotationTo;

		private float _currentRewardRotationDuration;

		private int _rewardRotationDirection;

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

		private void Update()
		{
		}

		private void RotateReward(Transform transformToRotate)
		{
		}

		private void RefreshDailyChallenge()
		{
		}

		public override FooterButton.FooterPayload GetButtonPayload()
		{
			return null;
		}
	}
}
