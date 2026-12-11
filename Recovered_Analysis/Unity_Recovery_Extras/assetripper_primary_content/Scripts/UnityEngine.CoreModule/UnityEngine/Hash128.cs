using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[UnityEngine.Scripting.UsedByNativeCode]
public struct Hash128 : IComparable, IComparable<Hash128>, IEquatable<Hash128>
{
	private uint m_u32_0;

	private uint m_u32_1;

	private uint m_u32_2;

	private uint m_u32_3;

	public bool isValid => false;

	public int CompareTo(Hash128 rhs)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static Hash128 Parse(string hashString)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string Hash128ToStringImpl(Hash128 hash)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void ComputeFromString(string data, ref Hash128 hash)
	{
	}

	public static Hash128 Compute(string data)
	{
		return default;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(Hash128 obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public int CompareTo(object obj)
	{
		return 0;
	}

	public static bool operator ==(Hash128 hash1, Hash128 hash2)
	{
		return false;
	}

	public static bool operator <(Hash128 x, Hash128 y)
	{
		return false;
	}

	public static bool operator >(Hash128 x, Hash128 y)
	{
		return false;
	}

	private static void Parse_Injected(string hashString, out Hash128 ret)
	{
		ret = default;
	}

	private static string Hash128ToStringImpl_Injected(ref Hash128 hash)
	{
		return null;
	}
}
