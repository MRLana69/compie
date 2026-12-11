using System.Runtime.Serialization;

namespace System.Threading;

[Serializable]
public class AbandonedMutexException : SystemException
{
	private int m_MutexIndex;

	private Mutex m_Mutex;

	public AbandonedMutexException()
	{
	}

	public AbandonedMutexException(int location, WaitHandle handle)
	{
	}

	private void SetupException(int location, WaitHandle handle)
	{
	}

	protected AbandonedMutexException(SerializationInfo info, StreamingContext context)
	{
	}
}
