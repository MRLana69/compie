using UnityEngine;

public class RotateAroundTransform : MonoBehaviour
{
	[SerializeField]
	private Transform _target;

	[SerializeField]
	private Vector3 _offset;

	private Vector3 _eulerAngles;

	private float _distance;

	private Vector3 _lastMousePosition;

	private void Update()
	{
	}
}
