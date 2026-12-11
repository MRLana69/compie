using UnityEngine;

namespace SYBO.Subway
{
	public class AnimatorStateTimeEvent : BaseAnimationEventTrigger
	{
		[SerializeField]
		private CharacterAnimationEventType _eventType;

		[SerializeField]
		private float _triggerTime;

		[SerializeField]
		private bool _triggerOnEarlyExit;

		private bool _triggered;

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void TriggerEvent()
		{
		}
	}
}
