using System.Collections.Generic;
using DG.Tweening;

namespace SYBO.Components.UI
{
	public class ScaleHideTransition : Transition
	{
		private float _time;

		private List<Tweener> _activeTweeners;

		public ScaleHideTransition(float time)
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
