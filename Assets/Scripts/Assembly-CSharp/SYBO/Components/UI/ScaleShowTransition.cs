using System.Collections.Generic;
using DG.Tweening;

namespace SYBO.Components.UI
{
	public class ScaleShowTransition : Transition
	{
		private float _time;

		private List<Tweener> _activeTweeners;

		public ScaleShowTransition(float time)
		{
		}

		protected override void DoTransition(AnimationTargets animationTargets)
		{
		}

		public override void StopTransition()
		{
		}

		private void NotifyOnDoneOnce(Tweener t)
		{
		}
	}
}
