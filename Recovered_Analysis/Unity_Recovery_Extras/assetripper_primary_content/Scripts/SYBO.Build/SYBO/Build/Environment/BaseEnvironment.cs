using System;
using UnityEngine;

namespace SYBO.Build.Environment;

[Serializable]
public abstract class BaseEnvironment
{
	[SerializeField]
	private string id;

	[SerializeField]
	private int priority;

	[SerializeField]
	private bool builtInEnvironment;

	[SerializeField]
	private string environmentScriptingDefine;

	public string Id => null;

	public int Priority => 0;

	public bool BuiltInEnvironment => false;

	public string EnvironmentScriptingDefine => null;

	protected BaseEnvironment(string id, int priority, string environmentScriptingDefine)
	{
	}

	protected BaseEnvironment(string id, int priority, string environmentScriptingDefine, bool builtInEnvironment)
	{
	}

	public BaseEnvironment()
	{
	}

	public static T CreateDummyEnvironment<T>()
	{
		return default;
	}
}
