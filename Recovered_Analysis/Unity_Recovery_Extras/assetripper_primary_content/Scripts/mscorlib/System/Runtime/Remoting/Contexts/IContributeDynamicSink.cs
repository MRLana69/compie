namespace System.Runtime.Remoting.Contexts;

public interface IContributeDynamicSink
{
	IDynamicMessageSink GetDynamicSink();
}
