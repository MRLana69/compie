using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

public interface IContributeClientContextSink
{
	IMessageSink GetClientContextSink(IMessageSink nextSink);
}
