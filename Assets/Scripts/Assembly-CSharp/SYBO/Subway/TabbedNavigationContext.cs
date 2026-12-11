using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class TabbedNavigationContext : DefaultNavigationContextBase
	{
		public const string MenuItem = "TabbedNavigationContext";

		[SerializeField]
		private int _tabIndex;

		public override StateInfo GetStateInfo()
		{
			return null;
		}
	}
}
