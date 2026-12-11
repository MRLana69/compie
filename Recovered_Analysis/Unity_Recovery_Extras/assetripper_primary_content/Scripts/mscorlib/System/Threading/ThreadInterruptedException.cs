using System.Runtime.Serialization;

namespace System.Threading;

[Serializable]
public class ThreadInterruptedException : SystemException
{
	public ThreadInterruptedException()
	{
	}

	protected ThreadInterruptedException(SerializationInfo info, StreamingContext context)
	{
	}
}
