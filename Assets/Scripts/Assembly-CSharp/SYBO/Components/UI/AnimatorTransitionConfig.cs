using UnityEngine;

namespace SYBO.Components.UI
{
	[CreateAssetMenu]
	public class AnimatorTransitionConfig : TransitionConfig
	{
		private const string Name = "AnimatorTransitionConfig";

		[SerializeField]
		private AnimatorTransitionTrigger _inTrigger;

		[SerializeField]
		private AnimatorTransitionTrigger _outTrigger;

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
