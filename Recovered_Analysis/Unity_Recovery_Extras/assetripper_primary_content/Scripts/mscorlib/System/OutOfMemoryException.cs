using System.Runtime.Serialization;

namespace System;

[Serializable]
public class OutOfMemoryException : SystemException
{
	public OutOfMemoryException()
	{
	}

	public OutOfMemoryException(string message)
	{
	}

	public OutOfMemoryException(string message, Exception innerException)
	{
	}

	protected OutOfMemoryException(SerializationInfo info, StreamingContext context)
	{
	}
}
