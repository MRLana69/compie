using UnityEngine;

namespace SYBO.Components.UI
{
	[CreateAssetMenu]
	public class InstantTransitionConfig : TransitionConfig
	{
		private const string Name = "InstantTransitionConfig";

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
