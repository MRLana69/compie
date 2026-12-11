namespace System.Runtime.CompilerServices;

public sealed class FixedBufferAttribute : Attribute
{
	private Type elementType;

	private int length;

	public Type ElementType => null;

	public int Length => 0;

	public FixedBufferAttribute(Type elementType, int length)
	{
	}
}
