using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting;

public interface IEnvoyInfo
{
	IMessageSink EnvoySinks { get; }
}
