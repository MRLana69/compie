using System;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class AdEnabledChallengeTierWidget : BaseDailyChallengeTierWidget
	{
		[SerializeField]
		private Animation _adTvAnimation;

		[SerializeField]
		private GameObject _adsRoot;

		[SerializeField]
		protected AdsButtonWidget _adsButton;

		public override void Initialize(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, Action<int> callback, int tierIndex, RectTransform tooltipContainer, Camera renderCamera, Transform renderModelsRoot)
		{
		}

		private void ShowAdPopup()
		{
		}

		private void OnAdPopupDone(bool watchedAd)
		{
		}

		protected override void HandleUnclaimedClicked()
		{
		}

		protected virtual void OnAdDonePlaying()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
