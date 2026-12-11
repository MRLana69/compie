using System.Collections.Generic;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class CharacterGrid : SkinnableItemGrid
	{
		protected override IItemSkinIdentifier SelectedItemIdentifier => null;

		protected override List<ISkinnableItem> GetItems()
		{
			return null;
		}
	}
}
