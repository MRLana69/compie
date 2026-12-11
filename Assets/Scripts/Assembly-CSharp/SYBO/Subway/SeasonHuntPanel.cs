using SYBO.Common;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntPanel : TabbedPanel, IRecycleScrollingProvider, ISeasonHuntPanel
	{
		private const string TierLockedHint = "ui.seasonHunt.rewardHint";

		private const string ClaimOtherRewardsHint = "ui.seasonHunt.getPreviousRewards";

		private const string TimeGatedHint = "ui.hunts.moreRewardsIn";

		private const string TimedTierToolTip = "ui.seasonHunt.timedTierTooltip";

		private const string RepeatingTierHint = "ui.seasonHunt.repeatingTierHint";

		private const string TierUnlocked = "ui.hunts.tierUnlocked";

		private const string RepeatingTierUnlocked = "ui.hunts.repeatingTierUnlocked";

		[SerializeField]
		private SeasonHuntTopBanner _topBanner;

		[SerializeField]
		private GameObject _seasonHuntExpiredNoData;

		[SerializeField]
		private GameObject _seasonHuntExpired;

		[SerializeField]
		private SeasonHuntUnlockTierSequence _unlockSequence;

		[SerializeField]
		private SYBOButton _infoButton;

		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private ScrollListSnapping _scrollListSnapping;

		[SerializeField]
		private Transform _elementsRoot;

		[SerializeField]
		private SeasonHuntTierWidget _tierPrefab;

		[SerializeField]
		private SeasonHuntTierWidget _firstTierPrefab;

		[SerializeField]
		private SeasonHuntTierWidget _lastTierPrefab;

		[SerializeField]
		private SeasonHuntTierWidget _repeatingTierPrefab;

		[SerializeField]
		private Camera _renderImageCamera;

		[SerializeField]
		private Transform _renderModelRoot;

		[SerializeField]
		private TextMeshProLocalized _unlockText;

		private SeasonHunt _currentSeasonHunt;

		private SeasonHuntPanelStateInfo _stateInfo;

		private Slice _parentSlice;

		private int _autoScrollIndex;

		private ITierVisualOverride _tierVisualOverride;

		private bool _hasBeenShown;

		private bool _waitingForNewSeasonPopup;

		private bool _isDirty;

		private RewardViewSystem _rewardViewSystem;

		protected override void OnEnable()
		{
		}

		private void HandleShowInfoPopup()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnPrepareShow()
		{
		}

		private void OnViewFullyShown()
		{
		}

		private void Update()
		{
		}

		private void HandleSeasonHuntRefreshed()
		{
		}

		private void DoOpenSequence()
		{
		}

		private string GetUnlockText()
		{
			return null;
		}

		private void Repopulate()
		{
		}

		private void AutoScrollToTarget()
		{
		}

		private void EnsureLayoutsReady()
		{
		}

		private int FindAutoScrollTarget(out bool immediate)
		{
			immediate = default;
			return 0;
		}

		public void ScrollToTier(int tierIndex, bool immediate = false)
		{
		}

		public UIRecycleScrollingSlot GetTierWidgetSlotTransform(int tierIndex)
		{
			return null;
		}

		public SeasonHuntTierWidget GetTierWidget(int tierIndex)
		{
			return null;
		}

		private bool TryShowNewSeasonPopup()
		{
			return false;
		}

		private void HideExpired()
		{
		}

		private void ShowExpired(bool hasData)
		{
		}

		private void TryPrepareAnimation()
		{
		}

		public void OverrideTierVisualStates(ITierVisualOverride tierOverride)
		{
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}

		private void BuildRegularTier(UIRecycleScrollingElement element, int index)
		{
		}

		private void BuildRepeatingTier(UIRecycleScrollingElement element)
		{
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public void HandleTryClaimReward(SeasonHuntTierWidget tierWidget)
		{
		}

		public void HandleProgressWidgetClicked()
		{
		}

		private void ShowToolTip(Transform anchor, string key, bool showTimer = false)
		{
		}

		public SeasonHuntTierVisualState GetTierVisualState(int tierIndex)
		{
			return SeasonHuntTierVisualState.Default;
		}

		public bool IsTierDisplayedAsCurrent(int tierIndex)
		{
			return false;
		}

		public void HandleTrySkipTier()
		{
		}

		private void HandleSeasonHuntTierSkipped(SeasonHuntTier skippedTier, Currency skipCost)
		{
		}

		public void DownloadUpdateAction()
		{
		}
	}
}
