namespace System.Runtime.InteropServices;

public sealed class DefaultDllImportSearchPathsAttribute : Attribute
{
	internal DllImportSearchPath _paths;

	public DefaultDllImportSearchPathsAttribute(DllImportSearchPath paths)
	{
	}
}
