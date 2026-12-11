using System;

namespace UnityEngine.Rendering;

public struct ShaderTagId(string name) : IEquatable<ShaderTagId>
{
	public static readonly ShaderTagId none;

	private int m_Id = 0;

	internal int id
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ShaderTagId other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
