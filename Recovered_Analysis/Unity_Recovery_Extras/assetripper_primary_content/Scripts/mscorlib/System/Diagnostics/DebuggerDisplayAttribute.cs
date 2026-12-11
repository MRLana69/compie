namespace System.Diagnostics;

public sealed class DebuggerDisplayAttribute : Attribute
{
	private string name;

	private string value;

	private string type;

	public DebuggerDisplayAttribute(string value)
	{
	}
}
