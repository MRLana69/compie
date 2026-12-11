namespace System.Runtime.Remoting.Channels;

public interface IChannelReceiver : IChannel
{
	object ChannelData { get; }

	void StartListening(object data);
}
