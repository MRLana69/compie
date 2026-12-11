using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public class InvalidFilterCriteriaException : ApplicationException
{
	public InvalidFilterCriteriaException()
	{
	}

	public InvalidFilterCriteriaException(string message)
	{
	}

	protected InvalidFilterCriteriaException(SerializationInfo info, StreamingContext context)
	{
	}
}
