using System;
using System.Collections.Generic;

namespace SYBO.Core.Settings;

public class SettingsManager
{
	private readonly Dictionary<Type, object> _cache;

	private readonly ISettingsReader[] _readers;

	private readonly ISettingsReadWriter _writer;

	public SettingsManager(ISettingsReadWriter writer, params ISettingsReader[] readers)
	{
	}

	public T Fetch<T>(bool fresh = false) where T : class
	{
		return null;
	}

	private static void MergeDefault<T>(Type type, ref T target, T source)
	{
	}

	private static bool IsDefaultValue(Type type, object value)
	{
		return false;
	}
}
