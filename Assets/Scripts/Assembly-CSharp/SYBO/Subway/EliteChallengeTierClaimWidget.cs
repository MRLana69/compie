using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class EliteChallengeTierClaimWidget : EliteChallengeTierWidget
	{
		[SerializeField]
		private TextMeshProLocalized _stickerLocalized;

		[SerializeField]
		private ChallengePlayerWidget _challengePlayer;

		private int _unlockedTierIndex;

		public override void Initialize(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, Action<int> callback, int tierIndex, RectTransform tooltipContainer, Camera renderCamera, Transform renderModelsRoot)
		{
		}

		private string GetStickerText()
		{
			return null;
		}

		protected override string GetLabelText()
		{
			return null;
		}

		protected override string GetTooltipTextKey()
		{
			return null;
		}
	}
}
