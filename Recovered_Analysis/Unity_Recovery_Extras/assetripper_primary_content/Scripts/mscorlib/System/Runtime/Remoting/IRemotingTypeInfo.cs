namespace System.Runtime.Remoting;

public interface IRemotingTypeInfo
{
	string TypeName { get; }

	bool CanCastTo(Type fromType, object o);
}
