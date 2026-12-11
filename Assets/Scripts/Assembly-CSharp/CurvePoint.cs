using UnityEngine;

public class CurvePoint : MonoBehaviour
{
	public float t;

	public bool smoothTangents;

	public CurvePointTangent customIn;

	public CurvePointTangent customOut;

	public float weight;

	public Vector3 TangentInPoint => default;

	public Vector3 TangentOutPoint => default;

	private string GetName()
	{
		return null;
	}

	public void OnDrawGizmosSelected()
	{
	}
}
