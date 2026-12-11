using UnityEngine;

namespace SYBO.Subway
{
	public class AnimatorRandomizer : BaseAnimatorRandomizer
	{
		[SerializeField]
		private int _options;

		[SerializeField]
		private ParameterSetMode _mode;

		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		protected override int GetRandomAnimation(SyboRandom syboRandom)
		{
			return 0;
		}
	}
}
