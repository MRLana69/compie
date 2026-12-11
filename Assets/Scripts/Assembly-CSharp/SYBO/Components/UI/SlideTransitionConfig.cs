using UnityEngine;

namespace SYBO.Components.UI
{
	[CreateAssetMenu]
	public class SlideTransitionConfig : ScriptedTransitionConfig
	{
		private const string Name = "SlideTransitionConfig";

		[SerializeField]
		private SlideDirection _slideDirection;

		public SlideDirection SlideDirection => SlideDirection.Left;

		public override Transition GetShowTransition()
		{
			return null;
		}

		public override Transition GetHideTransition()
		{
			return null;
		}
	}
}
