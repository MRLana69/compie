using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SocialMediaRewardWidget : ShopWidget
	{
		[SerializeField]
		private GameObject _claimRoot;

		[SerializeField]
		private GameObject _visitRoot;

		[SerializeField]
		private SYBOButton _claimButton;

		[SerializeField]
		private SYBOButton _visitButton;

		[SerializeField]
		private ImageLoader _iconSmallLoader;

		[SerializeField]
		private ImageLoader _iconBigLoader;

		[SerializeField]
		private RewardItemWidget _rewardItemWidget;

		private List<RewardItemData> _rewards;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		private void UpdateClaimState()
		{
		}

		private RewardItemData GetRewardItem()
		{
			return null;
		}

		private void UpdateVisitState()
		{
		}

		private void HandleClaimReward()
		{
		}

		private void OnClaimAndLeave(UIDialogWindowResult result)
		{
		}

		private void HandleVisitSite()
		{
		}

		private void OnLeave(UIDialogWindowResult result)
		{
		}

		protected override void HandlePurchaseCompleted(ProductData data)
		{
		}

		protected override bool InterestedInProduct(ProductData data)
		{
			return false;
		}

		private void RemoveButtonListeners()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
