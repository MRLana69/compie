using System.Runtime.Serialization;

namespace System;

[Serializable]
public class MissingMethodException : MissingMemberException, ISerializable
{
	[NonSerialized]
	private string signature;

	public override string Message => null;

	public MissingMethodException()
	{
	}

	public MissingMethodException(string message)
	{
	}

	protected MissingMethodException(SerializationInfo info, StreamingContext context)
	{
	}

	public MissingMethodException(string className, string methodName)
	{
	}

	private MissingMethodException(string className, string methodName, string signature, string message)
	{
	}
}
