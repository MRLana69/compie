using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Proxies;

public class ProxyAttribute : Attribute
{
	public virtual MarshalByRefObject CreateInstance(Type serverType)
	{
		return null;
	}

	public virtual RealProxy CreateProxy(ObjRef objRef, Type serverType, object serverObject, Context serverContext)
	{
		return null;
	}
}
