using System.Collections.Generic;
using System.Linq.Expressions;

namespace System.Dynamic;

public class DynamicMetaObject
{
	public static readonly DynamicMetaObject[] EmptyMetaObjects;

	public Expression Expression { get; }

	public BindingRestrictions Restrictions { get; }

	public object Value { get; }

	public bool HasValue { get; }

	public Type RuntimeType => null;

	public Type LimitType => null;

	public DynamicMetaObject(Expression expression, BindingRestrictions restrictions)
	{
	}

	public DynamicMetaObject(Expression expression, BindingRestrictions restrictions, object value)
	{
	}

	public virtual DynamicMetaObject BindGetMember(GetMemberBinder binder)
	{
		return null;
	}

	public virtual DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
	{
		return null;
	}

	public virtual IEnumerable<string> GetDynamicMemberNames()
	{
		return null;
	}

	public static DynamicMetaObject Create(object value, Expression expression)
	{
		return null;
	}
}
