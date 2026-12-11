using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class CurrencyPackVisuals : BaseCurrencyPackVisuals
	{
		[SerializeField]
		private ItemVisualSet _itemVisualSet;

		protected override IItemVisualSet ItemVisualSet => null;
	}
}
