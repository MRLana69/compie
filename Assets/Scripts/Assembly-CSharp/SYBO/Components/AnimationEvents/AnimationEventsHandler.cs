using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.AnimationEvents
{
	public class AnimationEventsHandler : MonoBehaviour
	{
		[HideInInspector]
		public AnimationClipEvent OnAnimationClipEvent;

		public List<AnimationClipEventEntry> AnimationClipEventEntries;

		public void Animator_OnAnimationClipEvent(Object obj)
		{
		}
	}
}
