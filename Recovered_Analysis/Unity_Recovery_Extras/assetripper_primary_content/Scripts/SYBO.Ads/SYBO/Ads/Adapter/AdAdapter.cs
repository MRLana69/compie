using System;
using UnityEngine;

namespace SYBO.Ads.Adapter;

[Serializable]
public struct AdAdapter(string identifier)
{
	public const string EmptyDisplayName = "Empty";

	public static readonly AdAdapter Empty;

	[SerializeField]
	private string _identifier = null;

	public string DisplayName => null;

	public string Id => null;

	public override bool Equals(object obj)
	{
		return false;
	}

	public static explicit operator AdAdapter(string str)
	{
		return default;
	}

	public static explicit operator string(AdAdapter adapter)
	{
		return null;
	}

	public static explicit operator int(AdAdapter adapter)
	{
		return 0;
	}

	public static explicit operator AdAdapter(int index)
	{
		return default;
	}

	public static bool operator ==(AdAdapter lhs, AdAdapter rhs)
	{
		return false;
	}

	public static bool operator !=(AdAdapter lhs, AdAdapter rhs)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
