using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntProgressWidget : BaseProgressWidget
	{
		[SerializeField]
		private TextMeshProUGUI _nextTierLabel;

		[SerializeField]
		private UITimeIndicator _timeGateTimeIndicator;

		[SerializeField]
		private UITimeUpdater _seasonTimeIndicator;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenLoader;

		[SerializeField]
		private bool _showClaimReward;

		[SerializeField]
		private bool _showExpired;

		[SerializeField]
		private bool _switchTierIndicatorBackgroundForRepeated;

		[SerializeField]
		private GameObject _regularTierIndicatorBackground;

		[SerializeField]
		private GameObject _repeatingTierIndicatorBackground;

		public Transform TierLabelAnchor => null;

		protected override void LoadAddressableItems()
		{
		}

		protected override IRewardProgress GetCurrentProgress()
		{
			return null;
		}

		protected override IRewardProgress GetLastProgressSnapshot()
		{
			return null;
		}

		protected override bool HasAnyProgress(IRewardProgress progress)
		{
			return false;
		}

		protected override void UpdateProgressState(IRewardProgress progress)
		{
		}

		private void UpdateTierIndicatorBackground(ISeasonHuntProgress progress)
		{
		}

		protected override void UpdateVisibleElements(IRewardProgress progress)
		{
		}

		private void UpdateSeasonTimer()
		{
		}

		private void CreateSeasonToken()
		{
		}
	}
}
