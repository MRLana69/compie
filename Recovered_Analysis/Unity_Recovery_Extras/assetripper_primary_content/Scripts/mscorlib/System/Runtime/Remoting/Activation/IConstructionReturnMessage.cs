using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation;

public interface IConstructionReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage
{
}
