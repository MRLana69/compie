using System;
using UnityEngine;

namespace SYBO.Components.Utilities;

[Serializable]
public struct Vector3i(int x, int y, int z)
{
	public int x = 0;

	public int y = 0;

	public int z = 0;

	public static Vector3i zero => default;

	public static Vector3i one => default;

	public static Vector3i forward => default;

	public static Vector3i back => default;

	public static Vector3i up => default;

	public static Vector3i down => default;

	public static Vector3i right => default;

	public static Vector3i left => default;

	public Vector3 AsVector3()
	{
		return default;
	}

	public static implicit operator Vector3(Vector3i v3i)
	{
		return default;
	}

	public static Vector3i operator +(Vector3i a, Vector3i b)
	{
		return default;
	}

	public static Vector3i operator -(Vector3i a, Vector3i b)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(Vector3i other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static Vector3i operator *(Vector3i a, int scale)
	{
		return default;
	}

	public static bool operator ==(Vector3i a, Vector3i b)
	{
		return false;
	}

	public static bool operator !=(Vector3i a, Vector3i b)
	{
		return false;
	}

	public static int Manhatten(Vector3i a, Vector3i b)
	{
		return 0;
	}
}
