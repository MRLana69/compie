using System;
using System.Runtime.CompilerServices;

namespace SYBO.Components.UI
{
	public abstract class Transition
	{
		[CompilerGenerated]
		private Action m_OnDone;

		private AnimationTargets _animationTargets;

		public event Action OnDone
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public virtual void Initialize(AnimationTargets animationTargets)
		{
		}

		public void StartTransition()
		{
		}

		protected abstract void DoTransition(AnimationTargets animationTargets);

		public virtual void StopTransition()
		{
		}

		protected void NotifyOnDone()
		{
		}
	}
}
