using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

public sealed class RuntimeVariablesExpression : Expression
{
	public ReadOnlyCollection<ParameterExpression> Variables { get; }
}
