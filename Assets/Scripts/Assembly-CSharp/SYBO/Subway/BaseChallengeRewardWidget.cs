using System;
using SYBO.Common;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseChallengeRewardWidget : CacheBehavior
	{
		[SerializeField]
		private Transform _tooltipAnchorPoint;

		private Action<int> _callback;

		protected int _tierIndex;

		protected RewardTierData _rewardTier;

		protected ChallengeInstanceData _challengeInstance;

		private RectTransform _tooltipContainer;

		protected Camera _renderCamera;

		protected Transform _renderModelsRoot;

		public virtual void Initialize(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, Action<int> callback, int tierIndex, RectTransform tooltipContainer, Camera renderCamera, Transform renderModelsRoot)
		{
		}

		protected string GetTooltipText()
		{
			return null;
		}

		protected abstract string GetTooltipTextKey();

		public void ButtonClicked()
		{
		}

		protected virtual void HandleUnclaimedClicked()
		{
		}

		protected virtual void HandleLockedClicked()
		{
		}

		protected void ShowLockedTooltip()
		{
		}

		protected string GetLockedText()
		{
			return null;
		}

		protected virtual void HandleClaimedClicked()
		{
		}

		protected void ShowTooltip(TooltipIdentifier identifier, TooltipData data)
		{
		}
	}
}
