using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class GetResultSlice : Slice
	{
		private const string WeekKey = "ui.toprun.week";

		private const string NoRewardsKey = "ui.toprun.topRunUnranked";

		private const float ApproximateAnimationTime = 4f;

		private const float AnimationLength = 2.5f;

		private const float MedalTargetScale = 110f;

		private const float MedalUndulateEvaluatorMultiplier = 100f;

		private const float MedalUndulateEvaluationSpeed = 0.005f;

		private const float MedalVerticalOffset = 200f;

		private const float FlashMidPoint = 0.95f;

		[SerializeField]
		private TextMeshProUGUI _score;

		[SerializeField]
		private TextMeshProUGUI _weekNumber;

		[SerializeField]
		private TextMeshProUGUI _rankingText;

		[SerializeField]
		private TextMeshProUGUI _countryText;

		[SerializeField]
		private MenuCharacter _character;

		[SerializeField]
		private GameObject _overlay;

		[SerializeField]
		private GameObject _firstStepSpeedUpButton;

		[SerializeField]
		private GameObject _textGroup;

		[SerializeField]
		private GameObject _tapToHighFiveText;

		[SerializeField]
		private GameObject _objectFlairsGroup;

		[SerializeField]
		private GameObject _countryGroup;

		[SerializeField]
		private GameObject _encouragementLabel;

		[SerializeField]
		private GameObject _checkMark;

		[SerializeField]
		private Transform _medalRoot;

		[SerializeField]
		private TopRunBracketVisuals _bracketVisuals;

		[SerializeField]
		private ParticleSystem _stars;

		[SerializeField]
		private GameObject _tapToCloseOverlay;

		[SerializeField]
		private AnimationCurve _medalRotationCurve;

		[SerializeField]
		private AnimationCurve _medalUndulateCurve;

		[SerializeField]
		private ImageLoader _countryFlagImageLoader;

		private bool _showMedal;

		private Color _alphaColor;

		private float _medalUndulationEvaluator;

		private float _dismissDelayTime;

		private float _speedupDelayTime;

		private float _currentTime;

		private Vector3 _medalRotation;

		private Tween _floatTween;

		private bool _spedUp;

		private List<RewardItemData> _pendingRewards;

		public override void PrepareShow()
		{
		}

		public override void UpdateSlice()
		{
		}

		public void DismissOverlay()
		{
		}

		public void SpeedUp()
		{
		}

		private IEnumerator Sequence()
		{
			return null;
		}

		private void UndulateMedal()
		{
		}

		private void SetStarsPlaying(bool play)
		{
		}

		private void SetCharacterAnimation()
		{
		}

		private void SetupNextStep()
		{
		}

		private void BringMedalToFront()
		{
		}

		private void UpdateScale(float curveEvaluation)
		{
		}

		private void UpdateRotation(float curveEvaluation)
		{
		}

		private void EnableRankedDisplay()
		{
		}

		private void EnableUnrankedDisplay()
		{
		}

		public void Close()
		{
		}

		private void OnLastRewardShown()
		{
		}
	}
}
