using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

public sealed class MemberInitExpression : Expression
{
	public NewExpression NewExpression { get; }

	public ReadOnlyCollection<MemberBinding> Bindings { get; }
}
