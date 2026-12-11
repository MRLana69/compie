namespace System.Linq.Expressions;

public class ConstantExpression : Expression
{
	public override Type Type => null;

	public sealed override ExpressionType NodeType => ExpressionType.Add;

	public object Value { get; }

	internal ConstantExpression(object value)
	{
	}

	protected internal override Expression Accept(ExpressionVisitor visitor)
	{
		return null;
	}
}
