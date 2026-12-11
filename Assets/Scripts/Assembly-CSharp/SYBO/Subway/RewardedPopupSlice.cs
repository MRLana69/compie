using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class RewardedPopupSlice<T> : Slice where T : RewardedPopupData
	{
		private PopupClosedEvent _popupClosedEvent;

		[SerializeField]
		private AdsButtonWidget _adsButtonWidget;

		private ViewConfig _parentViewConfig;

		private RewardViewSystem _rewardViewSystem;

		protected RewardedPopupStateInfo StateInfo { get; private set; }

		protected T RewardedPopupData { get; private set; }

		public override void PrepareShow()
		{
		}

		protected virtual void InitializeRewardedPopup()
		{
		}

		protected void NotifyPopupClosed(string action)
		{
		}

		public virtual void HandleOnClosePopup()
		{
		}

		public virtual void HandleOnAdButtonClicked()
		{
		}

		protected virtual void HandleOnWatchedAdSuccess()
		{
		}

		protected virtual void HandleOnWatchedAdFailure()
		{
		}

		protected virtual void ClosePopup()
		{
		}

		protected void GiveRewardAndClosePopup(RewardItemData rewardItem, RewardOrigin origin = RewardOrigin.RewardedVideo)
		{
		}

		protected void GiveRewardsAndClosePopup(List<RewardItemData> rewardItems, RewardOrigin origin = RewardOrigin.RewardedVideo)
		{
		}
	}
}
