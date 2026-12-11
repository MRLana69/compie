using System;
using DG.Tweening;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

public class NextStageWidget : MonoBehaviour
{
	private ChallengeInstanceData _challengeInstance;

	[SerializeField]
	private GameObject _completed;

	[SerializeField]
	private GameObject _gated;

	[SerializeField]
	private GameObject _nextStageIndicator;

	[SerializeField]
	private TextMeshProLocalized _nextStageIndicatorLabel;

	[SerializeField]
	private SYBOButton _skipButton;

	[SerializeField]
	private PriceDisplay _priceDisplay;

	[SerializeField]
	private TextMeshProLocalized _label;

	[SerializeField]
	private UITimeIndicator _timeIndicator;

	[SerializeField]
	private TextMeshProLocalized _stageLabel;

	[SerializeField]
	private Transform _animationTarget;

	[SerializeField]
	private float _animationLength;

	[SerializeField]
	private float _animationDelay;

	[SerializeField]
	private AnimationCurve _moveAnimationCurve;

	[SerializeField]
	private AnimationCurve _fadeAnimationCurve;

	private const string StageKey = "ui.challenge.stage";

	private const string StageReadyKey = "ui.challengeCity.stage_ready";

	private Action _onSkipStage;

	private TimeSpan _timeSpan;

	private DateTime _endTime;

	private bool _animating;

	public void Initialize(ChallengeInstanceData challengeInstance, Action onSkipStage)
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void UpdateVisuals()
	{
	}

	private void OnPurchaseCompleted(PurchaseEventData purchaseEventData)
	{
	}

	private void ProceedToNextGroup()
	{
	}

	public void Deactivate(bool fromAnimation = false)
	{
	}

	private Tween MoveIndicatorUp()
	{
		return null;
	}

	private Tween FadeIndicator()
	{
		return null;
	}
}
