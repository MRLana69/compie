namespace System.Linq.Expressions;

public sealed class LabelExpression : Expression
{
	public sealed override Type Type => null;

	public sealed override ExpressionType NodeType => ExpressionType.Add;

	public LabelTarget Target { get; }

	public Expression DefaultValue { get; }

	internal LabelExpression(LabelTarget label, Expression defaultValue)
	{
	}

	protected internal override Expression Accept(ExpressionVisitor visitor)
	{
		return null;
	}

	public LabelExpression Update(LabelTarget target, Expression defaultValue)
	{
		return null;
	}
}
