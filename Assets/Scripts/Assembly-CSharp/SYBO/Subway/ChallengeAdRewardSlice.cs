using System;
using System.Collections.Generic;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeAdRewardSlice : Slice
	{
		[SerializeField]
		private ModularRewardWidget[] _rewardWidgets;

		[SerializeField]
		private AdsButtonWidget _adsButton;

		[SerializeField]
		private TextMeshProLocalized _watchAdText;

		[SerializeField]
		private TextMeshProLocalized _multiplierText;

		private Action<bool> _callback;

		private int _multiplier;

		private List<RewardWithFallback> _rewardsWithFallback;

		public override void PrepareShow()
		{
		}

		private string GetMultiplierBadgeText()
		{
			return null;
		}

		private string GetWatchButtonText()
		{
			return null;
		}

		private void OnAdDonePlaying()
		{
		}

		public void ClaimBasicReward()
		{
		}
	}
}
