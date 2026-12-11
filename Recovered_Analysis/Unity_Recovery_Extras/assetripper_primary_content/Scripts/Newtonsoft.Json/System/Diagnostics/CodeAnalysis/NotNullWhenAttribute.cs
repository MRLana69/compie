namespace System.Diagnostics.CodeAnalysis;

internal sealed class NotNullWhenAttribute : Attribute
{
	private readonly bool ReturnValue;

	public NotNullWhenAttribute(bool returnValue)
	{
	}
}
