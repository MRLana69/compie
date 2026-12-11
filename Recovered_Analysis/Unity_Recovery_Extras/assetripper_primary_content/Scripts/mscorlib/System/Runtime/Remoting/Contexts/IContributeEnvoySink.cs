using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

public interface IContributeEnvoySink
{
	IMessageSink GetEnvoySink(MarshalByRefObject obj, IMessageSink nextSink);
}
