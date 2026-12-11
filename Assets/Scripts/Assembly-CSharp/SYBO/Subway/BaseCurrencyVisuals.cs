using System;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseCurrencyVisuals : ScriptableObject
	{
		[SerializeField]
		private CurrencyType _type;

		[SerializeField]
		private string _customFormat;

		[SerializeField]
		private bool _showIconWithAmount;

		public CurrencyType Type => CurrencyType.None;

		public string CustomFormat => null;

		public bool ShowIconWithAmount => false;

		public abstract Sprite Icon { get; }

		public abstract int PackCount { get; }

		public virtual void PreloadAssets(Action<CurrencyType> onDone)
		{
		}

		public virtual void CleanupAssets()
		{
		}

		protected abstract BaseCurrencyPackVisuals GetPack(int index);

		public BaseCurrencyPackVisuals GetPackVisuals(int amount)
		{
			return null;
		}
	}
}
