using UnityEngine;

namespace TMPro;

public struct Extents(Vector2 min, Vector2 max)
{
	internal static Extents zero;

	internal static Extents uninitialized;

	public Vector2 min = default;

	public Vector2 max = default;

	public override string ToString()
	{
		return null;
	}
}
