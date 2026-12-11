using System.Runtime.Serialization;

namespace System.Threading;

[Serializable]
public sealed class ThreadAbortException : SystemException
{
	private ThreadAbortException()
	{
	}

	internal ThreadAbortException(SerializationInfo info, StreamingContext context)
	{
	}
}
