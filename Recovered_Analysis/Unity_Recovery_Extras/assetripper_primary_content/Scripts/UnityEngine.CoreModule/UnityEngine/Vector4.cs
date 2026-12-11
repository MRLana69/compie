using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
[Il2CppEagerStaticClassConstruction]
public struct Vector4 : IEquatable<Vector4>, IFormattable
{
	public const float kEpsilon = 1E-05f;

	public float x = 0f;

	public float y = 0f;

	public float z = 0f;

	public float w = 0f;

	private static readonly Vector4 zeroVector;

	private static readonly Vector4 oneVector;

	private static readonly Vector4 positiveInfinityVector;

	private static readonly Vector4 negativeInfinityVector;

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int index)
	{
		return 0f;
	}

	public void set_Item(int index, float value)
	{
	}

	public float magnitude => 0f;

	public float sqrMagnitude => 0f;

	public static Vector4 zero => default;

	public Vector4(float x, float y, float z, float w)
	{
	}

	public Vector4(float x, float y, float z)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(Vector4 other)
	{
		return false;
	}

	public static float Dot(Vector4 a, Vector4 b)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector4 operator +(Vector4 a, Vector4 b)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector4 operator -(Vector4 a, Vector4 b)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector4 operator *(Vector4 a, float d)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector4 operator /(Vector4 a, float d)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Vector4 lhs, Vector4 rhs)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Vector4 lhs, Vector4 rhs)
	{
		return false;
	}

	public static implicit operator Vector4(Vector3 v)
	{
		return default;
	}

	public static implicit operator Vector3(Vector4 v)
	{
		return default;
	}

	public static implicit operator Vector4(Vector2 v)
	{
		return default;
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
