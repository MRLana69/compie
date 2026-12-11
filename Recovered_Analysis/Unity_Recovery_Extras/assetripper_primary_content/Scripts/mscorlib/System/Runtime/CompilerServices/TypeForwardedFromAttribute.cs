namespace System.Runtime.CompilerServices;

public sealed class TypeForwardedFromAttribute : Attribute
{
	private string assemblyFullName;

	public string AssemblyFullName => null;

	public TypeForwardedFromAttribute(string assemblyFullName)
	{
	}
}
