using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyVideoAdWatchingControl : RewardedAdWatchingControl
	{
		[SerializeField]
		private GameObject _extraRewardsVisualsRoot;

		[SerializeField]
		private GameObject _highValueRewardVisuals;

		[SerializeField]
		private GameObject _bundleRewardVisuals;

		[SerializeField]
		private RewardTypeVisuals[] _extraRewardsVisuals;

		[SerializeField]
		private TextMeshProLocalized _amountLocalized;

		[SerializeField]
		private SYBOButton _infoButton;

		private void Awake()
		{
		}

		protected override void UpdateVisuals()
		{
		}

		private void UpdateExtraInformation()
		{
		}

		private void SetExtraInformationFor(RewardTypeVisuals rewardsVisual)
		{
		}

		private string GetAmountText()
		{
			return null;
		}

		private void OnInfoButtonClick()
		{
		}

		private void ShowSingleRewards()
		{
		}

		public override AdPlacementOptionsId GetAdPlacementOptionsId()
		{
			return null;
		}

		protected override void WatchAdButton_OnWatchedAdSuccess()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
