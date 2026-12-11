namespace System.Runtime.Remoting.Channels;

public interface IClientChannelSinkProvider
{
	IClientChannelSinkProvider Next { set; }
}
