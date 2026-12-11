using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

public sealed class SwitchCase
{
	public ReadOnlyCollection<Expression> TestValues { get; }

	public Expression Body { get; }
}
