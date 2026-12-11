using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.AnimationEvents
{
	[Serializable]
	public class AnimationClipEvent : UnityEvent<AnimationClipEventType>
	{
		public AnimationClipEventType AnimationClipEventType;

		public AnimationEvent AnimationEvent;

		public AnimationClipEvent()
		{
		}

		public AnimationClipEvent(AnimationClipEventType animationClipEventType, AnimationEvent animationEvent)
		{
		}
	}
}
