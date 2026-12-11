using System;

namespace SYBO.Subway
{
	[Serializable]
	public class CharacterAnimatorStateEvents
	{
		public string State;

		public CharacterAnimationEventTrigger.AnimationClipEventInfo[] EventsByClip;
	}
}
