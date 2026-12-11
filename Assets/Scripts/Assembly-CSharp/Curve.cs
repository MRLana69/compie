using UnityEngine;

public class Curve
{
	public AnimationCurve curveX;

	public AnimationCurve curveY;

	public AnimationCurve curveZ;

	public Vector3 MinCoords { get; private set; }

	public Vector3 MaxCoords { get; private set; }

	public float MinTime { get; private set; }

	public float MaxTime { get; private set; }

	public void AddKey(float t, Vector3 value)
	{
	}

	public void AddKey(float t, Vector3 value, Vector3 inTangent, Vector3 outTangent)
	{
	}

	public void MoveKey(int index, float t, Vector3 value, Vector3 inTangent, Vector3 outTangent)
	{
	}

	public void MoveKey(int index, float t, Vector3 value)
	{
	}

	public void SmoothTangents(int index, float weight)
	{
	}

	public Vector3 Evaluate(float t)
	{
		return default;
	}

	public Vector3 EvaluateDerivative(float t)
	{
		return default;
	}

	public void DrawGizmos(Color color)
	{
	}

	private void UpdateMinMaxTime(float t)
	{
	}

	private void UpdateMinMaxCoords(Vector3 v)
	{
	}
}
