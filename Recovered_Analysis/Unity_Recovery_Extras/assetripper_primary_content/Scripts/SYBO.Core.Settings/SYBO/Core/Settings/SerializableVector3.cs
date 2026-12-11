using System;
using UnityEngine;

namespace SYBO.Core.Settings;

[Serializable]
public class SerializableVector3
{
	public float a;

	public float b;

	public float c;

	public Vector3 AsVector3()
	{
		return default;
	}

	public static implicit operator SerializableVector3(Vector3 v)
	{
		return null;
	}
}
