using System.Runtime.Serialization;

namespace System;

[Serializable]
public class ArrayTypeMismatchException : SystemException
{
	public ArrayTypeMismatchException()
	{
	}

	public ArrayTypeMismatchException(string message)
	{
	}

	protected ArrayTypeMismatchException(SerializationInfo info, StreamingContext context)
	{
	}
}
