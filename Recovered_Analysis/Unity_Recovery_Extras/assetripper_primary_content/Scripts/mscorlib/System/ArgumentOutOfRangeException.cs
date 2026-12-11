using System.Runtime.Serialization;

namespace System;

[Serializable]
public class ArgumentOutOfRangeException : ArgumentException, ISerializable
{
	private static string _rangeMessage;

	private object m_actualValue;

	private static string RangeMessage => null;

	public override string Message => null;

	public ArgumentOutOfRangeException()
	{
	}

	public ArgumentOutOfRangeException(string paramName)
	{
	}

	public ArgumentOutOfRangeException(string paramName, string message)
	{
	}

	public ArgumentOutOfRangeException(string paramName, object actualValue, string message)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	protected ArgumentOutOfRangeException(SerializationInfo info, StreamingContext context)
	{
	}
}
