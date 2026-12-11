namespace System.Linq.Expressions;

public sealed class GotoExpression : Expression
{
	public sealed override Type Type { get; }

	public sealed override ExpressionType NodeType => ExpressionType.Add;

	public Expression Value { get; }

	public LabelTarget Target { get; }

	public GotoExpressionKind Kind { get; }

	internal GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type)
	{
	}

	protected internal override Expression Accept(ExpressionVisitor visitor)
	{
		return null;
	}

	public GotoExpression Update(LabelTarget target, Expression value)
	{
		return null;
	}
}
