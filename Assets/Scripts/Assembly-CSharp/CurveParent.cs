using UnityEngine;

public class CurveParent : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private bool _disableGizmos;

	public Color color;

	private Vector3 _localPositionAtCaching;

	[SerializeField]
	private Curve _cachedCurve;

	[HideInInspector]
	[SerializeField]
	private bool _forceLinearZ;

	public float MaxTime => 0f;

	public float MinTime => 0f;

	public Curve CachedCurve => null;

	public void OnDrawGizmos()
	{
	}

	public Quaternion GetRotationForTime(float time, float timeOffset = 0.25f)
	{
		return default;
	}

	public Vector3 GetDerivativeForTime(float time)
	{
		return default;
	}

	public Vector3 GetLocalPositionForTime(float time)
	{
		return default;
	}

	public bool HasTimeForLocalZ(float z)
	{
		return false;
	}

	public float GetTimeForLocalZ(float z, bool clampForInvalidTime = false)
	{
		return 0f;
	}

	public float GetTimeForWorldZ(float z, bool clampForInvalidTime = false)
	{
		return 0f;
	}

	public bool HasTimeForWorldZ(float z)
	{
		return false;
	}

	public Vector3 GetWorldPositionForTime(float time, bool clampForInvalidTime = false)
	{
		return default;
	}

	public void ForceLinearZ(bool v)
	{
	}

	public string GetDebugText()
	{
		return null;
	}

	public void RecacheCurve()
	{
	}

	private void LinearizeZ()
	{
	}

	private static Curve CreateCurve(Transform curvePointsParent, Vector3 offset)
	{
		return null;
	}

	private static Curve CreateCurve(Transform curvePointsParent)
	{
		return null;
	}

	private void DrawCurve(Color color)
	{
	}
}
