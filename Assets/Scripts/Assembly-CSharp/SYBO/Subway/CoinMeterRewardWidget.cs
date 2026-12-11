using System;
using DG.Tweening;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class CoinMeterRewardWidget : AdEnabledChallengeTierWidget
	{
		[SerializeField]
		private Image _checkmark;

		[SerializeField]
		private NumberLocalized _scoreText;

		[SerializeField]
		private Image _closedBox;

		[SerializeField]
		private Image _openBox;

		[SerializeField]
		private Sprite _closedDefaultSprite;

		[SerializeField]
		private Sprite _openedDefaultSprite;

		[SerializeField]
		private Sprite _closedDoublerSprite;

		[SerializeField]
		private Sprite _openedDoublerSprite;

		[SerializeField]
		private Image _readyToClaimIndicator;

		[SerializeField]
		private RectTransform _rewardRoot;

		[SerializeField]
		private float _bounceTime;

		[SerializeField]
		private float _bounceAmount;

		[SerializeField]
		private bool _isLastReward;

		[SerializeField]
		private GameObject _notificationIconRoot;

		private Sequence _bounceSequence;

		private float _openBoxInitialY;

		public override void Initialize(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, Action<int> callback, int tierIndex, RectTransform tooltipContainer, Camera renderCamera, Transform renderModelsRoot)
		{
		}

		public void ShowUnlockAndRefreshState(RewardTierData rewardTier)
		{
		}

		private void RefreshState(RewardTierData rewardTier)
		{
		}

		protected override void HandleLockedClicked()
		{
		}

		protected override void HandleClaimedClicked()
		{
		}

		protected override string GetTooltipTextKey()
		{
			return null;
		}

		public RectTransform GetRewardRoot()
		{
			return null;
		}
	}
}
