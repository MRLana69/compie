using System;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

[Serializable]
public struct ControlPoint(Vector3 a, Vector3 b)
{
	public Vector3 a = default;

	public Vector3 b = default;

	public static ControlPoint operator +(ControlPoint cp, Vector3 v)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}
