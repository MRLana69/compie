using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

public interface IContributeServerContextSink
{
	IMessageSink GetServerContextSink(IMessageSink nextSink);
}
