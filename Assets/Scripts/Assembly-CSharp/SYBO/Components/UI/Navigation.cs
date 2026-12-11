using SYBO.Subway;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class Navigation : AbstractNavigation
	{
		[SerializeField]
		private bool _goBack;

		[SerializeField]
		private ViewConfigId _navigationTargetId;

		private NavigationManager _navigationManager;

		private void Awake()
		{
		}

		public override void ExecuteNavigation()
		{
		}
	}
}
