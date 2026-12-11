using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

public interface IContributeObjectSink
{
	IMessageSink GetObjectSink(MarshalByRefObject obj, IMessageSink nextSink);
}
