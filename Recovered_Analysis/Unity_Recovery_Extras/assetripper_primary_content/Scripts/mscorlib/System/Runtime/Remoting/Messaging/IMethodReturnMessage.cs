namespace System.Runtime.Remoting.Messaging;

public interface IMethodReturnMessage : IMethodMessage, IMessage
{
	Exception Exception { get; }

	object[] OutArgs { get; }

	object ReturnValue { get; }
}
