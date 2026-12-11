namespace System.Diagnostics;

public sealed class DebuggerTypeProxyAttribute : Attribute
{
	private string typeName;

	public DebuggerTypeProxyAttribute(Type type)
	{
	}
}
