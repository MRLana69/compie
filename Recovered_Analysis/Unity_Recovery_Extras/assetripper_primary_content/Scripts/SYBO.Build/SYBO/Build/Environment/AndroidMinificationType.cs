using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Build.Environment;

[Serializable]
public struct AndroidMinificationType
{
	public static readonly AndroidMinificationType None;

	public static readonly AndroidMinificationType ProGuard;

	public static readonly AndroidMinificationType Gradle;

	public static ReadOnlyCollection<AndroidMinificationType> All;

	[SerializeField]
	private string id = null;

	public string ID => null;

	private AndroidMinificationType(string id)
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

	public static explicit operator AndroidMinificationType(string id)
	{
		return default;
	}

	public static explicit operator int(AndroidMinificationType type)
	{
		return 0;
	}

	public static explicit operator string(AndroidMinificationType type)
	{
		return null;
	}

	public static bool operator ==(AndroidMinificationType lhs, AndroidMinificationType rhs)
	{
		return false;
	}

	public static bool operator !=(AndroidMinificationType lhs, AndroidMinificationType rhs)
	{
		return false;
	}

	public static explicit operator AndroidMinificationType(int index)
	{
		return default;
	}
}
