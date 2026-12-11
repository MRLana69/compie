using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class RewardMultiplierAdWatchingControl : RewardedAdWatchingControl
	{
		private const string DoubleUpTextKey = "ui.rewardDetails.getDoubleMultiplier";

		private const string HighMultiplierTextKey = "ui.rewardDetails.getHighMultiplier";

		private const string MultiplierTextKey = "ui.rewardDetails.multiplier";

		[SerializeField]
		private RewardDetailsWidget _rewardDetails;

		[SerializeField]
		private GameObject _doubleMultiplierRoot;

		[SerializeField]
		private GameObject _highMultiplierRoot;

		[SerializeField]
		private TextMeshProUGUI _doubleMultiplierText;

		[SerializeField]
		private TextMeshProUGUI _highMultiplierText;

		[SerializeField]
		private TextMeshProUGUI _bonusAmountText;

		private int _multiplier;

		protected override RewardItemData GetNextVideoReward()
		{
			return null;
		}

		protected override void UpdateVisuals()
		{
		}

		private void UpdateDoubleUpVisuals()
		{
		}

		private void UpdateHighMultiplierVisuals()
		{
		}

		protected override void WatchAdButton_OnWatchedAdSuccess()
		{
		}

		public override AdPlacementOptionsId GetAdPlacementOptionsId()
		{
			return null;
		}
	}
}
