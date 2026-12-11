namespace System.Runtime.CompilerServices;

public sealed class TupleElementNamesAttribute : Attribute
{
	private readonly string[] _transformNames;

	public TupleElementNamesAttribute(string[] transformNames)
	{
	}
}
