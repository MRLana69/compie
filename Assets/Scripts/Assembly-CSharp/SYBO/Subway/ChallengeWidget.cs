using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ChallengeWidget : BaseChallengeWidget
	{
		private class ChallengeWidgetAnimatingTier
		{
			public DailyChallengeTierWidget TierWidget;

			private float _animationWeight;

			public float CalculateWeight(float lastSeenScore, float currentScore)
			{
				return 0f;
			}

			public Tweener AnimateTowardsScore(float score, float weightToTimeRatio, TweenCallback onDone)
			{
				return null;
			}
		}

		[SerializeField]
		private RectTransform _contentRoot;

		[SerializeField]
		private EliteChallengeExpander _eliteExpanderWidgetPrefab;

		[SerializeField]
		private GameObject _eliteDescriptionWidgetPrefab;

		[SerializeField]
		private EliteChallengeHeaderWidget _eliteHeaderWidgetPrefab;

		[SerializeField]
		private GameObject _eliteDividerWidgetPrefab;

		[SerializeField]
		private EliteChallengeTierWidget _eliteTierWidgetPrefab;

		[SerializeField]
		private DailyChallengeTierWidget _tierWidgetPrefab;

		[SerializeField]
		private ChallengeCostWidget _challengeCostWidget;

		[SerializeField]
		private VerticalLayoutGroup _contentLayoutGroup;

		[SerializeField]
		private int _paddingWithElite;

		[SerializeField]
		private int _paddingWithoutElite;

		[SerializeField]
		private ScrollListSnapping _scrollSnapping;

		[SerializeField]
		private PlayerIndicatorTooltip _playerIndicatorTooltip;

		[SerializeField]
		private RectTransform _eliteTooltipAnchor;

		[SerializeField]
		private float _animationDelay;

		[SerializeField]
		private float _minDuration;

		[SerializeField]
		private float _maxDuration;

		[SerializeField]
		private AnimationCurve _durationSelectionCurve;

		[SerializeField]
		private float _scrollStartDelay;

		[SerializeField]
		private AnimationCurve _animationScrollCurve;

		[SerializeField]
		private float _playerMoveDelay;

		[SerializeField]
		private AnimationCurve _playerMoveCurve;

		[SerializeField]
		private NextStageWidget _nextStageWidget;

		private ChallengePlayerWidget _meIndicator;

		private List<DailyChallengeTierWidget> _tierWidgets;

		private List<EliteChallengeTierWidget> _eliteTierWidgets;

		private EliteChallengeHeaderWidget _eliteHeaderWidget;

		private GameObject _eliteDividerWidget;

		private EliteChallengeExpander _eliteExpanderWidget;

		private GameObject _eliteDescriptionWidget;

		private Transform _playerIndicatorRoot;

		private List<ChallengeWidgetAnimatingTier> _animatingTiers;

		private int _eliteTooltipId;

		private Coroutine _processGroupCoroutine;

		private ChallengeManager _challengeManager;

		public override void DisplayChallenge(ChallengeInstanceData challengeInstance, Camera renderCamera, Transform renderModelsRoot, bool accessEnabled)
		{
		}

		private void OnDisable()
		{
		}

		private void RefreshAccess()
		{
		}

		public void HandleChallengeGroupUpdated(ChallengeGroup group)
		{
		}

		private IEnumerator ProcessNextFrame(ChallengeGroup group)
		{
			return null;
		}

		public void ShowMeIndicator(bool animating)
		{
		}

		private void RefreshUI(bool isAnimating)
		{
		}

		private void OnEnterEliteTiers()
		{
		}

		private int AddWidgetsToList<T>(RectTransform root, IReadOnlyList<T> widgets, int widgetCounter, int totalWidgets, int siblingIndex = -1) where T : BaseDailyChallengeTierWidget
		{
			return 0;
		}

		private int AddWidgetToList(RectTransform root, GameObject widget, int widgetCounter, int siblingIndex = -1)
		{
			return 0;
		}

		private void AnimateProgress()
		{
		}

		private void AnimateNextTierProgress(float weightToTimeRatio)
		{
		}

		private void CleanPrevious()
		{
		}

		private void HandleClaimRewardClicked(int index)
		{
		}

		private void RebuildUI()
		{
		}

		private void HandleStageUpdate(AccessState accessState)
		{
		}

		private void OnSkipStage()
		{
		}

		private void ShowMeIndicator(ChallengeMetaPlayer player, bool animating)
		{
		}

		private void ShowPlayerIndicators(List<ChallengeMetaPlayer> metaPlayers)
		{
		}
	}
}
