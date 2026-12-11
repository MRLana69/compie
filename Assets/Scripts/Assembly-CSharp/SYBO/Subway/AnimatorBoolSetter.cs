using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class AnimatorBoolSetter : StateMachineBehaviour
	{
		[SerializeField]
		private StateMachineMessage _message;

		[SerializeField]
		private BoolVariable _variable;

		[SerializeField]
		private bool _value;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
