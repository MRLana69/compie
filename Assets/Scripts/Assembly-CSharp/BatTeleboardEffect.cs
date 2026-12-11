using System.Collections;
using UnityEngine;

public class BatTeleboardEffect : ATeleboardEffect
{
	[SerializeField]
	private Animation _animation;

	[SerializeField]
	private string _leftAnimationName;

	[SerializeField]
	private string _rightAnimationName;

	[SerializeField]
	private Transform _endPoof;

	[SerializeField]
	private Vector3 _offset;

	[SerializeField]
	private float _reappearDelay;

	private bool _overrideEnd;

	private Vector3 pos;

	private bool _correctEndYPos;

	public override void StartTeleBoardEffect()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public override void ResetTeleboardEffect()
	{
	}

	private IEnumerator ResetCharacterTeleportFX()
	{
		return null;
	}
}
