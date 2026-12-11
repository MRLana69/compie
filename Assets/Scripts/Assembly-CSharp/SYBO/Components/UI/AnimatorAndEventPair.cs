using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	internal class AnimatorAndEventPair
	{
		public Animator Animator;

		public AnimationTargetEvents Events;

		public Action OnDoneDelegate;

		private int _triggerHash;

		public AnimatorAndEventPair(Animator animator, AnimationTargetEvents events, string fallbackTrigger)
		{
		}

		public void TryUpdateTriggerHash(string trigger)
		{
		}

		public void SetTriggerInAnimator()
		{
		}
	}
}
