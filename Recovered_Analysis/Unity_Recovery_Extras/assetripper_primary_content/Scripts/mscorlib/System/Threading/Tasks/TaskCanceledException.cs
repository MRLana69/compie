using System.Runtime.Serialization;

namespace System.Threading.Tasks;

[Serializable]
public class TaskCanceledException : OperationCanceledException
{
	[NonSerialized]
	private Task m_canceledTask;

	public TaskCanceledException()
	{
	}

	public TaskCanceledException(Task task)
	{
	}

	protected TaskCanceledException(SerializationInfo info, StreamingContext context)
	{
	}
}
