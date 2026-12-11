using SYBO.Common;
using UnityEngine;

public class AnimatorEventRaiser : StateMachineBehaviour
{
	public EventChannel EventChannel;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
