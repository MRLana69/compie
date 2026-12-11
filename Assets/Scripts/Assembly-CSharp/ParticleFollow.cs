using UnityEngine;

public class ParticleFollow : MonoBehaviour
{
	public Transform Target;

	public float TweenTime;

	public float SineOffset;

	public float SineSpeed;

	public float RotationTweenTime;

	private float tweenVelocity;

	private Vector3 baseRotation;

	private float tweenRotVelocity;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void LateUpdate()
	{
	}
}
