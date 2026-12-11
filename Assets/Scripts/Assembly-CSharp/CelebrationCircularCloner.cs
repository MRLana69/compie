using UnityEngine;

public class CelebrationCircularCloner : MonoBehaviour
{
	public enum Axis
	{
		X = 0,
		Y = 1,
		Z = 2
	}

	[SerializeField]
	private GameObject _targetObject;

	[SerializeField]
	private int _copyCount;

	[SerializeField]
	private bool _destroyOriginal;

	[SerializeField]
	private Axis _axis;

	[SerializeField]
	private bool _alignToCloner;

	private float _radius;

	private void Awake()
	{
	}

	private Vector3 CalcCenterOffset(int index)
	{
		return default;
	}

	private void OnDrawGizmos()
	{
	}
}
