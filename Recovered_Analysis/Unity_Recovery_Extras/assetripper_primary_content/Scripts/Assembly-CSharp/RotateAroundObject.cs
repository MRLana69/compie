using UnityEngine;

public class RotateAroundObject : MonoBehaviour
{
	[SerializeField]
	private Transform _pivot;

	[SerializeField]
	private Vector2 _rotationSpeeds;

	[SerializeField]
	private bool _invertMouseX;

	[SerializeField]
	private bool _invertMouseY;

	[SerializeField]
	private bool _autoRotate;

	private void Update()
	{
	}
}
