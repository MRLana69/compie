using System;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Loggers
{
	public class LogChannelCrashlytics : ILogChannel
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

		public LogChannelCrashlytics(string name)
		{
		}

		public LogChannelCrashlytics(string name, LogLevel level)
		{
		}

		public LogChannelCrashlytics(string name, LogLevel level, ILogger logger)
		{
		}

		public void Debug(string msg)
		{
		}

		public void Info(string msg)
		{
		}

		public void Warning(string msg)
		{
		}

		public void CrashlyticsWarning(string msg)
		{
		}

		public void Error(string msg)
		{
		}

		public void Exception(Exception ex)
		{
		}

		public void CrashlyticsException(string message, Exception ex)
		{
		}

		public void CrashlyticsException(Exception ex)
		{
		}

		private bool ShouldLog(LogLevel logLevel)
		{
			return false;
		}
	}
}
