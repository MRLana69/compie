using UnityEngine;

public class RandomizeAnimatorStartAndSpeedState : StateMachineBehaviour
{
	[SerializeField]
	private string _stateNameToPlay;

	[SerializeField]
	private float _speedMin;

	[SerializeField]
	private float _speedMax;

	private float _startTime;

	private bool _hadFirstRun;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
