using UnityEngine;

namespace SYBO.Components.UI
{
	[CreateAssetMenu]
	public class ScaleTransitionConfig : ScriptedTransitionConfig
	{
		private const string Name = "ScaleTransitionConfig";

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
