using System;
using System.Collections.Generic;

namespace SYBO.Core.Settings;

public class SettingsReaderFiles : SettingsReader
{
	protected readonly ISettingsSerializer _serializer;

	protected readonly string _path;

	public SettingsReaderFiles(ISettingsSerializer serializer, string path)
	{
	}

	public override (T, List<Exception>) ReadWithExceptions<T>()
	{
		return default;
	}

	public override bool HasContainer<T>()
	{
		return false;
	}
}
