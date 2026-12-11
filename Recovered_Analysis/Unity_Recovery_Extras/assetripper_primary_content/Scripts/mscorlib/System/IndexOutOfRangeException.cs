using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class IndexOutOfRangeException : SystemException
{
	public IndexOutOfRangeException()
	{
	}

	public IndexOutOfRangeException(string message)
	{
	}

	public IndexOutOfRangeException(string message, Exception innerException)
	{
	}

	internal IndexOutOfRangeException(SerializationInfo info, StreamingContext context)
	{
	}
}
