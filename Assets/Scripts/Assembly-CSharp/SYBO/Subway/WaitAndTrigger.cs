using UnityEngine;

namespace SYBO.Subway
{
	public class WaitAndTrigger : StateMachineBehaviour
	{
		[SerializeField]
		private float _minWaitTime;

		[SerializeField]
		private float _maxWaitTime;

		[SerializeField]
		private string _triggerName;

		[SerializeField]
		private ParameterSetMode _mode;

		private float _waitTime;

		private bool _triggered;

		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
		{
		}

		private void SetWaitTime(Animator animator)
		{
		}
	}
}
