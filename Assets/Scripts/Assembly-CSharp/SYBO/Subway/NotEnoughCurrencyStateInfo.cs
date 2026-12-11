using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class NotEnoughCurrencyStateInfo : StateInfo
	{
		public ProductData Product;

		public int AmountNeeded;

		public CurrencyType CurrencyType;

		public UnityAction<bool> Callback;

		public bool DismissWhenClosing;
	}
}
