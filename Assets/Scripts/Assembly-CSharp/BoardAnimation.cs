using System.Collections;
using UnityEngine;

public class BoardAnimation : MonoBehaviour
{
	private bool _animateFloating;

	private Transform boardObject;

	private Vector3 startPosition;

	private Vector3 startRotation;

	[SerializeField]
	private float xPositiondifference;

	[SerializeField]
	private float yPositiondifference;

	[SerializeField]
	private float zPositiondifference;

	[SerializeField]
	private float xPositionSpeed;

	[SerializeField]
	private float yPositionSpeed;

	[SerializeField]
	private float zPositionSpeed;

	[SerializeField]
	private float xRotationDifference;

	[SerializeField]
	private float yRotationDifference;

	[SerializeField]
	private float zRotationDifference;

	[SerializeField]
	private float xRotationSpeed;

	[SerializeField]
	private float yRotationSpeed;

	[SerializeField]
	private float zRotationSpeed;

	private float delay;

	private bool set;

	private void Start()
	{
	}

	private void Init(Transform transform)
	{
	}

	private IEnumerator BoardFloating()
	{
		return null;
	}
}
