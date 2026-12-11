using System.Collections.Generic;

namespace SYBO.Core.Logging;

public static class LogChannels
{
	private class RegisteredChannel
	{
		public readonly ILogChannel Channel;

		public readonly LogLevel Level;

		public RegisteredChannel(ILogChannel channel)
		{
		}
	}

	private static Dictionary<string, RegisteredChannel> _channels;

	private static LogChannelSettings _channelsSettings;

	private static int _channelsGeneration;

	static LogChannels()
	{
	}

	public static ILogChannel Register(ILogChannel channel)
	{
		return null;
	}

	public static ILogChannel Unity(string name, LogLevel level)
	{
		return null;
	}
}
