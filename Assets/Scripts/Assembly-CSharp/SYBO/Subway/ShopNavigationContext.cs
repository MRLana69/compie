using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class ShopNavigationContext : TabbedNavigationContext
	{
		private const string ShopNavigationMenuItem = "ShopNavigationContext";

		[SerializeField]
		private int _offersIndex;

		[SerializeField]
		private int _storeIndex;

		public override StateInfo GetStateInfo()
		{
			return null;
		}

		private int GetDefaultIndex()
		{
			return 0;
		}
	}
}
