using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Build.Signing;

[Serializable]
public struct AndroidSigning
{
	public static readonly AndroidSigning Development;

	public static readonly AndroidSigning Upload;

	public static ReadOnlyCollection<AndroidSigning> All;

	[SerializeField]
	private string id = null;

	public string ID => null;

	private AndroidSigning(string id)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public static explicit operator AndroidSigning(string id)
	{
		return default;
	}

	public static explicit operator AndroidSigning(int index)
	{
		return default;
	}

	public static explicit operator int(AndroidSigning signing)
	{
		return 0;
	}

	public static explicit operator string(AndroidSigning signing)
	{
		return null;
	}

	public static bool operator ==(AndroidSigning lhs, AndroidSigning rhs)
	{
		return false;
	}

	public static bool operator !=(AndroidSigning lhs, AndroidSigning rhs)
	{
		return false;
	}
}
