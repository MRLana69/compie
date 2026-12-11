using UnityEngine;

namespace SYBO.Subway
{
	public class ConditionalParameterModifier : StateMachineBehaviour
	{
		[SerializeField]
		private AnimatorParameterCondition _condition;

		[Space]
		[SerializeField]
		private string _targetParameter;

		[SerializeField]
		private ParameterSetMode _mode;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void CheckCondition(Animator animator)
		{
		}
	}
}
