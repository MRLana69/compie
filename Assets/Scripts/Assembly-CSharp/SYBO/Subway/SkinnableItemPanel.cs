using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class SkinnableItemPanel : TabbedPanel
	{
		[SerializeField]
		protected SkinnableItemGrid _itemGrid;

		[SerializeField]
		protected SkinnableItemDetailsWidget _itemDetails;

		private Slice _parentSlice;

		private bool _parentHiding;

		private bool _hasBeenShown;

		protected abstract IItemSkinIdentifier GetItemIdentifierFromNotification(string notificationPath);

		protected abstract ISkinnableItem GetItem(string itemId);

		protected abstract bool IsItemAvailable(IItemSkinIdentifier item);

		protected abstract void SelectItem(ISkinnableItem item);

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected virtual bool ShouldApplySliceState(ItemPanelStateInfo stateInfo)
		{
			return false;
		}

		private void OnPrepareHide()
		{
		}

		protected void InitializeDetailsPanel(IItemSkinIdentifier itemToDisplay)
		{
		}

		private void SetAutoSelectFromNotification()
		{
		}

		private void HandleCellDoubleClicked(SkinnableItemGridCell gridCell)
		{
		}

		private void HandleCellClicked(SkinnableItemGridCell gridCell)
		{
		}

		protected void UpdateTabNotification()
		{
		}
	}
}
