using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public abstract class BaseCurrencyPackVisuals
	{
		[SerializeField]
		private IntInterval _currencyRange;

		public IntInterval CurrencyRange => default;

		protected abstract IItemVisualSet ItemVisualSet { get; }

		public bool IsInRange(int amount)
		{
			return false;
		}

		public Sprite GetIcon()
		{
			return null;
		}

		public GameObject GetMenuModelPrefab()
		{
			return null;
		}
	}
}
