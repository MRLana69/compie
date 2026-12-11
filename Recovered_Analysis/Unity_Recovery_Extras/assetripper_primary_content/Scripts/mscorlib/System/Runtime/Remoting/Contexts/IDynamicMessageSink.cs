using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

public interface IDynamicMessageSink
{
	void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync);

	void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync);
}
