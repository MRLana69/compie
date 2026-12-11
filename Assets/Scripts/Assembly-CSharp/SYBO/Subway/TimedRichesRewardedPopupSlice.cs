using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class TimedRichesRewardedPopupSlice : RewardedPopupSlice<TimedRichesRewardedPopupData>
	{
		[SerializeField]
		private Image _timerImage;

		[SerializeField]
		private RewardItemWidget _firstRewardWidget;

		[SerializeField]
		private RewardItemWidget _secondRewardWidget;

		private List<RewardItemData> _rewards;

		private float _timer;

		private bool _timerPaused;

		private LootTableDataCollection LootTableData => null;

		protected override void InitializeRewardedPopup()
		{
		}

		public override void UpdateSlice()
		{
		}

		public override void HandleOnAdButtonClicked()
		{
		}

		protected override void HandleOnWatchedAdSuccess()
		{
		}

		protected override void HandleOnWatchedAdFailure()
		{
		}

		private void HandleOnTimedOut()
		{
		}
	}
}
