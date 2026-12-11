using System.Collections.Generic;
using DG.Tweening;

namespace SYBO.Components.UI
{
	public class SlideShowTransition : Transition
	{
		private float _time;

		private SlideDirection _direction;

		private bool _hasNotifiedOnDone;

		private List<Tweener> _tweeners;

		public SlideShowTransition(float time, SlideDirection fromDirection = SlideDirection.Left)
		{
		}

		protected override void DoTransition(AnimationTargets animationTargets)
		{
		}

		public override void StopTransition()
		{
		}

		private void NotifyOnDoneOnce()
		{
		}
	}
}
