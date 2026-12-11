namespace System.Diagnostics;

public sealed class DebuggerBrowsableAttribute : Attribute
{
	private DebuggerBrowsableState state;

	public DebuggerBrowsableAttribute(DebuggerBrowsableState state)
	{
	}
}
