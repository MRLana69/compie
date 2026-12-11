using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Core.Settings;

public abstract class SettingsReader : ISettingsReader
{
	private readonly ILogger _settingsLogger;

	protected SettingsReader(ILogger settingsLogger = null)
	{
	}

	public virtual T ReadSafe<T>() where T : class
	{
		return null;
	}

	public virtual (T, List<Exception>) ReadWithExceptions<T>() where T : class
	{
		return default;
	}

	public virtual bool HasContainer<T>() where T : class
	{
		return false;
	}
}
