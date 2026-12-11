using System.Collections;
using DG.Tweening;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTierWidget : UIRecycleScrollingElement
	{
		[SerializeField]
		private SeasonHuntTierVisuals[] _tierVisuals;

		[SerializeField]
		private RectTransform _tipAnchor;

		[SerializeField]
		private SeasonTierRewardItemsWidget _tierRewards;

		[SerializeField]
		private SYBOButton _tierRewarsdButton;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private AnimationClip _resetClip;

		[SerializeField]
		private AnimationClip _hideDividerClip;

		[SerializeField]
		private AnimationClip _showDividerClip;

		[SerializeField]
		private AnimationClip _showDividerTimeGatedClip;

		[SerializeField]
		private AnimationClip _unlockClip;

		[SerializeField]
		private AnimationClip _unlockClaimableClip;

		[SerializeField]
		private GameObject[] _currentTierElements;

		protected SeasonHuntTierVisualState _tierState;

		protected ISeasonHuntPanel _panel;

		private Sequence _unlockSequence;

		public SeasonHuntTier Tier { get; private set; }

		public Transform TipAnchor => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public override void CleanupElement()
		{
		}

		public void Populate(SeasonHuntTier tier, ISeasonHuntPanel panel, Camera renderCamera, Transform renderModelRoot)
		{
		}

		private void SetTierState(SeasonHuntTier tier)
		{
		}

		private IEnumerator RefreshStateDelayed()
		{
			return null;
		}

		protected void RefreshVisualState(SeasonHuntTier tier)
		{
		}

		private void SetupMainReward(SeasonHuntTier tier, Camera renderCamera, Transform renderModelRoot)
		{
		}

		public void PlayShowDividerAnimation(bool timeGated)
		{
		}

		public void PlayHideDividerAnimation()
		{
		}

		public void PrepareForUnlockAnimation()
		{
		}

		public virtual void PlayUnlockAnimation(float delay = 0f, bool becomeClaimable = false)
		{
		}

		private void PlayUnlockClaimable()
		{
		}

		private void PlayUnlock()
		{
		}

		public virtual void OnMainRewardClicked()
		{
		}

		public void OnSkipTierClicked()
		{
		}
	}
}
