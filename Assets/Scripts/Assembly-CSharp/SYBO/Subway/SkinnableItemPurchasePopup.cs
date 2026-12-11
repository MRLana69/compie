using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class SkinnableItemPurchasePopup : Slice
	{
		[SerializeField]
		private SkinnableItemDetailsWidget _characterWidget;

		[SerializeField]
		private SkinnableItemDetailsWidget _boardWidget;

		[SerializeField]
		private RewardViewSystem _rewardViewSystem;

		[SerializeField]
		private bool _autoCloseOnPurchase;

		private ISkinnableItem _currentItem;

		private string _selectedSkin;

		private bool _autoClose;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void HideAll()
		{
		}

		private void ShowItem(SkinnableItemDetailsWidget widget)
		{
		}

		private void OnSelectedItemChanged(string skin)
		{
		}

		private void OnCharacterAdded(CharacterOutfitIdentifier characterOutfitIdentifier, RewardOrigin origin)
		{
		}

		private void OnBoardAdded(BoardUpgradeIdentifier boardUpgradeIdentifier, RewardOrigin origin)
		{
		}

		private void OnItemAdded(IItemSkinIdentifier identifier, RewardOrigin origin)
		{
		}

		private void HandleLastRewardShown()
		{
		}
	}
}
