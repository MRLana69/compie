namespace System.Runtime.InteropServices;

public sealed class ComVisibleAttribute : Attribute
{
	internal bool _val;

	public ComVisibleAttribute(bool visibility)
	{
	}
}
