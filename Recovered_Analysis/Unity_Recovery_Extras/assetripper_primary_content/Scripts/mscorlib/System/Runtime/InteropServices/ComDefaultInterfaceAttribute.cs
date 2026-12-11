namespace System.Runtime.InteropServices;

public sealed class ComDefaultInterfaceAttribute : Attribute
{
	internal Type _val;

	public ComDefaultInterfaceAttribute(Type defaultInterface)
	{
	}
}
