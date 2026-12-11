using System;
using System.Collections.Generic;

namespace Firebase.Crashlytics;

internal class LoggedException : Exception
{
	public string Name { get; private set; }

	public string CustomStackTrace { get; private set; }

	public Dictionary<string, string>[] ParsedStackTrace { get; private set; }

	public LoggedException(string name, string message, string stackTrace)
	{
	}

	public static LoggedException FromException(Exception exception)
	{
		return null;
	}
}
