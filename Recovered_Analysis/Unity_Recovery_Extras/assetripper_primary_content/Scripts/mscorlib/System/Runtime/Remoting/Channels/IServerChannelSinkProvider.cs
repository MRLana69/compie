namespace System.Runtime.Remoting.Channels;

public interface IServerChannelSinkProvider
{
	IServerChannelSinkProvider Next { set; }
}
