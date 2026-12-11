namespace System.Runtime.Remoting.Activation;

public interface IActivator
{
	IActivator NextActivator { get; }

	IConstructionReturnMessage Activate(IConstructionCallMessage msg);
}
