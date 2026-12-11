using System.Runtime.Serialization;

namespace System;

[Serializable]
public class TimeZoneNotFoundException : Exception
{
	public TimeZoneNotFoundException(string message, Exception innerException)
	{
	}

	protected TimeZoneNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}

	public TimeZoneNotFoundException()
	{
	}
}
