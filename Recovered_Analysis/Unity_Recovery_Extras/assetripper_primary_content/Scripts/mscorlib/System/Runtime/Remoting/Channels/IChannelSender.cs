using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels;

public interface IChannelSender : IChannel
{
	IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI);
}
