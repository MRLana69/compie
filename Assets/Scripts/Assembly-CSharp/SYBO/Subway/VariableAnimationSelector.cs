using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class VariableAnimationSelector : StateMachineBehaviour
	{
		[SerializeField]
		private string _selectionParameter;

		[SerializeField]
		private IntVariable _variable;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void SetParameter(Animator animator)
		{
		}

		private AnimatorControllerParameterType GetParameterType(Animator animator, string parameter)
		{
			return (AnimatorControllerParameterType)0;
		}
	}
}
