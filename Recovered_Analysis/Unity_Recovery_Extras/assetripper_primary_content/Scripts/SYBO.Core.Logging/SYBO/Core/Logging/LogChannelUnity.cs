using System;
using UnityEngine;

namespace SYBO.Core.Logging;

public class LogChannelUnity : ILogChannel
{
	private readonly string _name;

	private readonly LogLevel _initialLevel;

	private LogLevel _currentLevel;

	private ILogger _logger;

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

	public LogChannelUnity(string name, LogLevel level)
	{
	}

	public LogChannelUnity(string name, LogLevel level, ILogger logger)
	{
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

	private bool ShouldLog(LogLevel logLevel)
	{
		return false;
	}
}
