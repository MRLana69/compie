using System.Reflection;

namespace System;

public struct TypedReference
{
	private RuntimeTypeHandle type;

	private IntPtr Value;

	private IntPtr Type;

	internal bool IsNull => false;

	public static TypedReference MakeTypedReference(object target, FieldInfo[] flds)
	{
		return default;
	}

	private static TypedReference MakeTypedReferenceInternal(object target, FieldInfo[] fields)
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public static void SetTypedReference(TypedReference target, object value)
	{
	}
}
