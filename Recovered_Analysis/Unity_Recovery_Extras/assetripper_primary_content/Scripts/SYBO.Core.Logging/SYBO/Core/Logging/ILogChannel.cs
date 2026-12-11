using System;

namespace SYBO.Core.Logging;

public interface ILogChannel
{
	string Name { get; }

	LogLevel Level { get; set; }

	void Info(string msg);

	void Warning(string msg);

	void Error(string msg);

	void Exception(Exception ex);
}
