using System.Collections.Generic;

namespace SYBO.Components.UI
{
	public class AnimateInTransition : Transition
	{
		private const string InstantInTriggerName = "InstantInTrigger";

		private List<AnimatorAndEventPair> _animators;

		private string _parsedInTrigger;

		public AnimateInTransition(string trigger)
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
