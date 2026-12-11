using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class BoardsPanel : SkinnableItemPanel
	{
		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void MarkBoardNotificationsAsSeen()
		{
		}

		protected override bool ShouldApplySliceState(ItemPanelStateInfo stateInfo)
		{
			return false;
		}

		private void HandleBoardsRefreshed()
		{
		}

		protected override IItemSkinIdentifier GetItemIdentifierFromNotification(string notificationPath)
		{
			return null;
		}

		protected override bool IsItemAvailable(IItemSkinIdentifier item)
		{
			return false;
		}

		protected override void SelectItem(ISkinnableItem item)
		{
		}

		protected override ISkinnableItem GetItem(string itemId)
		{
			return null;
		}

		private void HandleSelectedBoardChanged(AvailableBoard board)
		{
		}

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier obj)
		{
		}

		private void HandleBoardUpgradeStateChanged(AvailableBoard board)
		{
		}
	}
}
