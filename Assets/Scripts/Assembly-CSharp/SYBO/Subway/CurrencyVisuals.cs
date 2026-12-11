using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CurrencyVisuals : BaseCurrencyVisuals
	{
		private const string MenuItem = "CurrencyVisuals";

		[SerializeField]
		private Sprite _icon;

		[SerializeField]
		private List<CurrencyPackVisuals> _packs;

		public override Sprite Icon => null;

		public override int PackCount => 0;

		protected override BaseCurrencyPackVisuals GetPack(int index)
		{
			return null;
		}
	}
}
