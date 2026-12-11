namespace System.Linq.Expressions.Interpreter;

internal struct LocalDefinition
{
	public int Index { get; } = 0;

	public ParameterExpression Parameter { get; } = null;

	internal LocalDefinition(int localIndex, ParameterExpression parameter)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
