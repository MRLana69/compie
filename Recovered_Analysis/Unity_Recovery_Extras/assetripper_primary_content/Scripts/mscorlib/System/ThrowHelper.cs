using System.Runtime.CompilerServices;

namespace System;

internal static class ThrowHelper
{
	internal static void ThrowArgumentNullException(ExceptionArgument argument)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentNullException(ExceptionArgument argument)
	{
		return null;
	}

	internal static void ThrowArrayTypeMismatchException_ArrayTypeMustBeExactMatch(Type type)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArrayTypeMismatchException_ArrayTypeMustBeExactMatch(Type type)
	{
		return null;
	}

	internal static void ThrowArgumentException_InvalidTypeWithPointersNotSupported(Type type)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentException_InvalidTypeWithPointersNotSupported(Type type)
	{
		return null;
	}

	internal static void ThrowIndexOutOfRangeException()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateIndexOutOfRangeException()
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument)
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException()
	{
	}

	internal static void ThrowWrongValueTypeArgumentException(object value, Type targetType)
	{
	}

	internal static void ThrowKeyNotFoundException()
	{
	}

	internal static void ThrowArgumentException(ExceptionResource resource)
	{
	}

	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource)
	{
	}

	internal static void ThrowInvalidOperationException(ExceptionResource resource)
	{
	}

	internal static void ThrowNotSupportedException(ExceptionResource resource)
	{
	}

	internal static void IfNullAndNullsAreIllegalThenThrow<T>(object value, ExceptionArgument argName)
	{
	}

	internal static string GetArgumentName(ExceptionArgument argument)
	{
		return null;
	}

	internal static string GetResourceName(ExceptionResource resource)
	{
		return null;
	}
}
