using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class AddressableCurrencyPackVisuals : BaseCurrencyPackVisuals
	{
		[SerializeField]
		private AddressableSeasonalCurrencyVisualSet _itemVisualSet;

		protected override IItemVisualSet ItemVisualSet => null;

		public bool IsComplete => false;

		public void ReloadAssets(Action<bool> onDoneLoading)
		{
		}

		public void CleanupAssets()
		{
		}
	}
}
