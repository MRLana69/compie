using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Build.Environment;

[Serializable]
public struct CompressionType
{
	public static readonly CompressionType Default;

	public static readonly CompressionType LZ4;

	public static readonly CompressionType LZ4HC;

	public static ReadOnlyCollection<CompressionType> All;

	[SerializeField]
	private string id = null;

	public string ID => null;

	private CompressionType(string id)
	{
	}

	public override bool Equals(object obj)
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

	public static explicit operator CompressionType(string id)
	{
		return default;
	}

	public static explicit operator int(CompressionType type)
	{
		return 0;
	}

	public static explicit operator string(CompressionType type)
	{
		return null;
	}

	public static bool operator ==(CompressionType lhs, CompressionType rhs)
	{
		return false;
	}

	public static bool operator !=(CompressionType lhs, CompressionType rhs)
	{
		return false;
	}

	public static explicit operator CompressionType(int index)
	{
		return default;
	}
}
