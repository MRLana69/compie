using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Linq.Expressions;

internal class BlockExpressionList : IList<Expression>, ICollection<Expression>, IEnumerable<Expression>, IEnumerable
{
	private readonly BlockExpression _block;

	private readonly Expression _arg0;

	// C# has no syntax for parameterized property 'Item'.
	public Expression get_Item(int index)
	{
		return null;
	}

	[ExcludeFromCodeCoverage]
	public void set_Item(int index, Expression value)
	{
	}

	public int Count => 0;

	[ExcludeFromCodeCoverage]
	public bool IsReadOnly => false;

	internal BlockExpressionList(BlockExpression provider, Expression arg0)
	{
	}

	public int IndexOf(Expression item)
	{
		return 0;
	}

	[ExcludeFromCodeCoverage]
	public void Insert(int index, Expression item)
	{
	}

	[ExcludeFromCodeCoverage]
	public void RemoveAt(int index)
	{
	}

	[ExcludeFromCodeCoverage]
	public void Add(Expression item)
	{
	}

	[ExcludeFromCodeCoverage]
	public void Clear()
	{
	}

	public bool Contains(Expression item)
	{
		return false;
	}

	public void CopyTo(Expression[] array, int index)
	{
	}

	[ExcludeFromCodeCoverage]
	public bool Remove(Expression item)
	{
		return false;
	}

	public IEnumerator<Expression> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
