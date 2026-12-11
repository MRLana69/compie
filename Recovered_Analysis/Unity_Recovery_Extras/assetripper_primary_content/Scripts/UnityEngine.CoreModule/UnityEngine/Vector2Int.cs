using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[Il2CppEagerStaticClassConstruction]
[UnityEngine.Scripting.UsedByNativeCode]
public struct Vector2Int : IEquatable<Vector2Int>, IFormattable
{
	private int m_X = 0;

	private int m_Y = 0;

	private static readonly Vector2Int s_Zero;

	private static readonly Vector2Int s_One;

	private static readonly Vector2Int s_Up;

	private static readonly Vector2Int s_Down;

	private static readonly Vector2Int s_Left;

	private static readonly Vector2Int s_Right;

	public int x
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
		}
	}

	public int y
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
		}
	}

	public static Vector2Int zero => default;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2Int(int x, int y)
	{
	}

	public static implicit operator Vector2(Vector2Int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Vector2Int lhs, Vector2Int rhs)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Vector2Int lhs, Vector2Int rhs)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool Equals(object other)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(Vector2Int other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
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
