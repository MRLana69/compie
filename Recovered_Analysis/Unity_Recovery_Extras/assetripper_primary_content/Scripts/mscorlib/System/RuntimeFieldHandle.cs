using System.Reflection;
using System.Runtime.Serialization;

namespace System;

[Serializable]
public struct RuntimeFieldHandle : ISerializable
{
	private IntPtr value = (IntPtr)0;

	public IntPtr Value => (IntPtr)0;

	internal RuntimeFieldHandle(IntPtr v)
	{
	}

	private RuntimeFieldHandle(SerializationInfo info, StreamingContext context)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static void SetValueInternal(FieldInfo fi, object obj, object value)
	{
	}

	internal static void SetValue(RtFieldInfo field, object obj, object value, RuntimeType fieldType, FieldAttributes fieldAttr, RuntimeType declaringType, ref bool domainInitialized)
	{
	}

	internal unsafe static void SetValueDirect(RtFieldInfo field, RuntimeType fieldType, void* pTypedRef, object value, RuntimeType contextType)
	{
	}
}
