using System;
using UnityEngine;

namespace SYBO.Core.Settings;

[Serializable]
public class SerializableVector4
{
	public float a;

	public float b;

	public float c;

	public float d;

	public static implicit operator SerializableVector4(Vector4 v)
	{
		return null;
	}
}
