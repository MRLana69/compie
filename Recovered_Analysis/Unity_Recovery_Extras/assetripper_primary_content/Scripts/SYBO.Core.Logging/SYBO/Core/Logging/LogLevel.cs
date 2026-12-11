using System;

namespace SYBO.Core.Logging;

[Flags]
public enum LogLevel
{
	None = 0,
	Error = 1,
	Warning = 2,
	Info = 4,
	Debug = 8,
	All = -1
}
