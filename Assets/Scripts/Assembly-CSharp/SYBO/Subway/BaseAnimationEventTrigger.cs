using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseAnimationEventTrigger : StateMachineBehaviour, ICharacterAnimationEventTrigger
	{
		[SerializeField]
		protected bool _debug;

		protected ICharacterAnimationEventListener _listener;

		public void SetListener(ICharacterAnimationEventListener listener)
		{
		}
	}
}
