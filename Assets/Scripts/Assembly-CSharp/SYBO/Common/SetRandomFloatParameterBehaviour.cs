using UnityEngine;

namespace SYBO.Common
{
	public class SetRandomFloatParameterBehaviour : StateMachineBehaviour
	{
		[SerializeField]
		private string _parameterName;

		[SerializeField]
		private float _minimum;

		[SerializeField]
		private float _maximum;

		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
