using System.Runtime.Serialization;

namespace System;

[Serializable]
public class InvalidTimeZoneException : Exception
{
	public InvalidTimeZoneException(string message)
	{
	}

	public InvalidTimeZoneException(string message, Exception innerException)
	{
	}

	protected InvalidTimeZoneException(SerializationInfo info, StreamingContext context)
	{
	}

	public InvalidTimeZoneException()
	{
	}
}
