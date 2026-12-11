using System;
using System.Collections.Generic;
using DG.Tweening;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyChallengeTierWidget : AdEnabledChallengeTierWidget
	{
		[SerializeField]
		private TextMeshProLocalized _scoreRequiredText;

		[SerializeField]
		private GameObject _lockedBackground;

		[SerializeField]
		private GameObject _unclaimedBackground;

		[SerializeField]
		private GameObject _claimedBackground;

		[SerializeField]
		private GameObject _unlockedScoreBackground;

		[SerializeField]
		private Progress _progressFill;

		[SerializeField]
		private ChallengePlayerWidget _playerWidgetPrefab;

		[SerializeField]
		private ChallengePlayerWidget _meWidgetPrefab;

		[SerializeField]
		private Transform _playerIndicatorRoot;

		[SerializeField]
		private RectTransform _playerIndicatorAnimationReference;

		[SerializeField]
		private Vector2ParameterSet _scoreBounce;

		[SerializeField]
		private Vector2ParameterSet _bgBounce;

		[SerializeField]
		private Animation[] _rewardClaimAnimations;

		[SerializeField]
		private ChallengeTierColorSchemaReceiver _colorReceiver;

		private string _challengeID;

		private List<ChallengePlayerWidget> _playerIndicators;

		private float _displayedScore;

		private bool _hasPendingBackgroundUpdate;

		public float ScoreMin { get; private set; }

		public float ScoreMax { get; private set; }

		public void SetupScoreLimits(float displayedScore, float scoreMin, float scoreMax)
		{
		}

		public void SetupColorSchema(string schemaID)
		{
		}

		public void RefreshState()
		{
		}

		protected override void OnAdDonePlaying()
		{
		}

		public Tweener AnimateTowardsScore(float score, float time, TweenCallback onDone)
		{
			return null;
		}

		public float GetRelativeAnimationTime(float preAnimationScore, float targetScore)
		{
			return 0f;
		}

		public Tweener AddPlayerIndicator(ChallengePlayerWidget playerIndicator, float score, float movementDuration)
		{
			return null;
		}

		private void RefreshText()
		{
		}

		private string GetLocalizedRequirementText()
		{
			return null;
		}

		protected override string GetTooltipTextKey()
		{
			return null;
		}

		private void RefreshBackground(bool animate = false)
		{
		}

		private void RefreshProgressFill()
		{
		}

		public void CreatePlayerIndicators(List<ChallengeMetaPlayer> players, Action<ChallengeMetaPlayer, GameObject> ShowTooltip)
		{
		}

		public ChallengePlayerWidget CreatePlayerIndicator(ChallengeMetaPlayer player, Action<ChallengeMetaPlayer, GameObject> ShowTooltip, string decorationImage = null)
		{
			return null;
		}

		private float GetRelativeYPosition(float score)
		{
			return 0f;
		}

		private void ClearPlayers()
		{
		}
	}
}
