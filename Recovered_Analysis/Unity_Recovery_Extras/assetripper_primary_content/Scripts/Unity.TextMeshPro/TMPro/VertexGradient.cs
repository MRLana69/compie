using System;
using UnityEngine;

namespace TMPro;

[Serializable]
public struct VertexGradient
{
	public Color topLeft = default;

	public Color topRight = default;

	public Color bottomLeft = default;

	public Color bottomRight = default;

	public VertexGradient(Color color)
	{
	}

	public VertexGradient(Color color0, Color color1, Color color2, Color color3)
	{
	}
}
