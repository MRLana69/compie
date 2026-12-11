using System.Collections;

namespace System.Runtime.Remoting.Messaging;

public interface IMessage
{
	IDictionary Properties { get; }
}
