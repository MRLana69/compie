using System;
using UnityEngine;

namespace TMPro;

[Serializable]
public struct Mesh_Extents(Vector2 min, Vector2 max)
{
	public Vector2 min = default;

	public Vector2 max = default;

	public override string ToString()
	{
		return null;
	}
}
