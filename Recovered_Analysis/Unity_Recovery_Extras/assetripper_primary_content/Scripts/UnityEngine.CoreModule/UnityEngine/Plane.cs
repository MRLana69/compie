using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public struct Plane(Vector3 inNormal, Vector3 inPoint) : IFormattable
{
	private Vector3 m_Normal = default;

	private float m_Distance = 0f;

	public bool Raycast(Ray ray, out float enter)
	{
		enter = default;
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}
}
