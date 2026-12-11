using System;

namespace SYBO.Core.Logging;

public class LogChannelNull : ILogChannel
{
	public string Name => null;

	public LogLevel Level
	{
		get
		{
			return LogLevel.None;
		}
		set
		{
		}
	}

	public void Info(string msg)
	{
	}

	public void Warning(string msg)
	{
	}

	public void Error(string msg)
	{
	}

	public void Exception(Exception ex)
	{
	}
}
