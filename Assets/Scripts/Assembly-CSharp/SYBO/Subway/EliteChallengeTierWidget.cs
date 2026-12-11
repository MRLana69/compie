using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class EliteChallengeTierWidget : BaseDailyChallengeTierWidget
	{
		[SerializeField]
		private TextMeshProLocalized _LabelLocalized;

		protected EliteRewardTierData _eliteTier;

		public override void Initialize(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, Action<int> callback, int tierIndex, RectTransform tooltipContainer, Camera renderCamera, Transform renderModelsRoot)
		{
		}

		protected virtual string GetLabelText()
		{
			return null;
		}

		protected override string GetTooltipTextKey()
		{
			return null;
		}

		protected override void HandleUnclaimedClicked()
		{
		}
	}
}
