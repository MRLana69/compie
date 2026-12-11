namespace UnityEngine;

public sealed class RangeAttribute : PropertyAttribute
{
	public readonly float min;

	public readonly float max;

	public RangeAttribute(float min, float max)
	{
	}
}
