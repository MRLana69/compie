using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Build.Environment;

[Serializable]
public struct ScriptingImplementationType
{
	public static readonly ScriptingImplementationType Mono2x;

	public static readonly ScriptingImplementationType IL2CPP;

	public static readonly ScriptingImplementationType WinRTDotNET;

	public static readonly ScriptingImplementationType Default;

	public static ReadOnlyCollection<ScriptingImplementationType> All;

	[SerializeField]
	private string id = null;

	public string ID => null;

	private ScriptingImplementationType(string id)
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

	public static explicit operator ScriptingImplementationType(string id)
	{
		return default;
	}

	public static explicit operator int(ScriptingImplementationType type)
	{
		return 0;
	}

	public static explicit operator string(ScriptingImplementationType type)
	{
		return null;
	}

	public static bool operator ==(ScriptingImplementationType lhs, ScriptingImplementationType rhs)
	{
		return false;
	}

	public static bool operator !=(ScriptingImplementationType lhs, ScriptingImplementationType rhs)
	{
		return false;
	}

	public static explicit operator ScriptingImplementationType(int index)
	{
		return default;
	}
}
