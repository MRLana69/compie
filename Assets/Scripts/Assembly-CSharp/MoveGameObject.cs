using SYBO.Subway.Cameras;
using UnityEngine;

public class MoveGameObject : MonoBehaviour
{
	private const float MinCameraSpeedDelta = 0.15f;

	public Vector3 vector;

	public float MaxMagnitude;

	public float Speed;

	[OptionalField]
	public Transform model;

	private CharacterCamera characterCamera;

	private float _speedMultiplier;

	private float _lastCameraSpeed;

	private Vector3 _startLocal;

	public float SpeedMultiplier
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public void UpdatePosition(Vector3 localPos)
	{
	}

	public void Update()
	{
	}
}
