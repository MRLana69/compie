using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThreeSeparateProductsPromotionsPopup : PromotionPopup
	{
		[SerializeField]
		private List<SYBOButton> _purchaseButtons;

		[SerializeField]
		private List<SYBOButton> _viewButtons;

		[SerializeField]
		private List<BaseRewardWidget> _rewardItemWidgets;

		[SerializeField]
		private List<AddedMultiplierWidget> _eventMultipliers;

		[SerializeField]
		[Space]
		private ImageLoader _promotionImageLoader;

		[SerializeField]
		private Transform _rewardItemRoot;

		[SerializeField]
		private Camera _3dCamera;

		private Sprite _defaultPromotionImage;

		public override void PrepareShow()
		{
		}

		public override void UpdateContext()
		{
		}

		public override void Hide()
		{
		}

		private void RemoveButtonListeners()
		{
		}

		protected override void ApplyStateInfo(ProductPromotionStateInfo stateInfo)
		{
		}

		private void SetProducts()
		{
		}

		private void TrySetEventMultipliers(RewardItemData productReward, int rewardIndex)
		{
		}

		private void SetButtons()
		{
		}

		private void NavigateToItemView(IItemSkinIdentifier identifier, string viewId)
		{
		}

		private void NavigateToSeasonHuntView(IItemSkinIdentifier identifier)
		{
		}

		private void UpdatePurchaseButton(SYBOButton button, ProductData data)
		{
		}
	}
}
