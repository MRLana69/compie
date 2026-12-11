namespace System.Runtime.InteropServices;

public sealed class InterfaceTypeAttribute : Attribute
{
	internal ComInterfaceType _val;

	public InterfaceTypeAttribute(ComInterfaceType interfaceType)
	{
	}
}
