using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class CharactersPanel : SkinnableItemPanel
	{
		protected override void OnEnable()
		{
		}

		private void MarkCharacterNotificationsAsSeen()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override bool ShouldApplySliceState(ItemPanelStateInfo stateInfo)
		{
			return false;
		}

		private void HandleAvailableCharactersRefreshed()
		{
		}

		protected override ISkinnableItem GetItem(string itemId)
		{
			return null;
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

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier character)
		{
		}
	}
}
