using UnityEngine;

namespace SYBO.Common
{
	public class SetLoopRandomIntParameterBehaviour : StateMachineBehaviour
	{
		[SerializeField]
		private string _parameterName;

		[SerializeField]
		private int _minimum;

		[SerializeField]
		private int _maximum;

		[SerializeField]
		private float _cooldown;

		private int _randomValue;

		private float _timer;

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
