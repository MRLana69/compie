using System.Runtime.Serialization;

namespace System;

[Serializable]
public class DivideByZeroException : ArithmeticException
{
	public DivideByZeroException()
	{
	}

	public DivideByZeroException(string message)
	{
	}

	public DivideByZeroException(string message, Exception innerException)
	{
	}

	protected DivideByZeroException(SerializationInfo info, StreamingContext context)
	{
	}
}
