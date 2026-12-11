using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

public sealed class ListInitExpression : Expression
{
	public NewExpression NewExpression { get; }

	public ReadOnlyCollection<ElementInit> Initializers { get; }
}
