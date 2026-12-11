using System.Collections.Generic;

namespace SYBO.Components.UI
{
	public class AnimateOutTransition : Transition
	{
		private const string InstantOutTriggerName = "InstantOutTrigger";

		private List<AnimatorAndEventPair> _animators;

		private string _parsedInTrigger;

		public AnimateOutTransition(string trigger)
		{
		}

		public override void Initialize(AnimationTargets animationTargets)
		{
		}

		protected override void DoTransition(AnimationTargets animationTargets)
		{
		}

		private void NotifyOnDoneOnce(AnimatorAndEventPair pair)
		{
		}
	}
}
