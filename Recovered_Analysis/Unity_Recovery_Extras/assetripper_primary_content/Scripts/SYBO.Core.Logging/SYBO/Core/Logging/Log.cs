using System;

namespace SYBO.Core.Logging;

public class Log
{
	public static readonly Log Null;

	public readonly ILogChannel Channel;

	public Log(ILogChannel channel)
	{
	}

	public void Info(string msg)
	{
	}

	public void InfoFormat(string format, params object[] args)
	{
	}

	public void Warning(string msg)
	{
	}

	public void WarningFormat(string format, params object[] args)
	{
	}

	public void Error(string msg)
	{
	}

	public void ErrorFormat(string format, params object[] args)
	{
	}

	public void Exception(Exception expection)
	{
	}
}
