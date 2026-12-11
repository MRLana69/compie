using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class MissionsNavigationContext : TabbedNavigationContext
	{
		private const string MissionsNavigationMenuItem = "MissionsNavigationContext";

		[SerializeField]
		private int _missionsIndex;

		[SerializeField]
		private int _achievementsIndex;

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
