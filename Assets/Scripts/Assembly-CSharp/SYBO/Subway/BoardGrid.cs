using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoardGrid : SkinnableItemGrid
	{
		[SerializeField]
		private Camera _gridCamera;

		[SerializeField]
		private Transform _grid3DElementsRoot;

		protected override IItemSkinIdentifier SelectedItemIdentifier => null;

		protected override List<ISkinnableItem> GetItems()
		{
			return null;
		}

		protected override void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}
	}
}
