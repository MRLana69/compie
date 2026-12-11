using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class StateLifetimeEvents : StateMachineBehaviour
	{
		[SerializeField]
		private EventChannel _onStateEnter;

		[SerializeField]
		private EventChannel _onStateExit;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
