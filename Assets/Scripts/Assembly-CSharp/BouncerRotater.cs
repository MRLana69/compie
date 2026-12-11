using UnityEngine;

public class BouncerRotater : MonoBehaviour
{
	[SerializeField]
	private float yRotateSpeed;

	[SerializeField]
	private float yBounceAmp;

	[SerializeField]
	private float yBounceSpeed;

	[SerializeField]
	private float timeOffset;

	private Vector3 initialTransform;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
