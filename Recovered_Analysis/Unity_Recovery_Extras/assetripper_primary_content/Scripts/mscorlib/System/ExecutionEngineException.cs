using System.Runtime.Serialization;

namespace System;

[Serializable]
[Obsolete]
public sealed class ExecutionEngineException : SystemException
{
	public ExecutionEngineException()
	{
	}

	public ExecutionEngineException(string message)
	{
	}

	public ExecutionEngineException(string message, Exception innerException)
	{
	}

	internal ExecutionEngineException(SerializationInfo info, StreamingContext context)
	{
	}
}
