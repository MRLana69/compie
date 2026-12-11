using UnityEngine;

namespace SYBO.Common
{
	public class SetRandomIntParameterBehaviour : StateMachineBehaviour
	{
		[SerializeField]
		private string _parameterName;

		[SerializeField]
		private int _minimum;

		[SerializeField]
		private int _maximum;

		private int _randomValue;

		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
		}
	}
}
