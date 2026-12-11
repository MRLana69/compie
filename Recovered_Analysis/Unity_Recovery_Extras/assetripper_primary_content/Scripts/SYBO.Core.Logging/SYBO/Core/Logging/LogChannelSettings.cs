using System.Collections.Generic;
using SYBO.Core.Settings;

namespace SYBO.Core.Logging;

public class LogChannelSettings : ISettingsMergable<LogChannelSettings>
{
	public Dictionary<string, LogLevel> Levels;

	public bool TryGetLevel(string channel, out LogLevel level)
	{
		level = default;
		return false;
	}

	public void MergeSettings(LogChannelSettings other)
	{
	}
}
