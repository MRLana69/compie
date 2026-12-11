using System;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public interface ISkinnableItemGrid
	{
		event Action<IItemSkinIdentifier> OnHighlightedItemChanged;

		void HandleCellSelected(SkinnableItemGridCell gridCell);

		void HandleCellCleanedUp(SkinnableItemGridCell gridCell);
	}
}
