namespace System.Runtime.Remoting.Channels;

public interface IChannel
{
	string ChannelName { get; }

	int ChannelPriority { get; }
}
