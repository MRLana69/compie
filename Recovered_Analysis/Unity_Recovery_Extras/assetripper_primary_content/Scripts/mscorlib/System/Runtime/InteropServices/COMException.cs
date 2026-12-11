using System.Runtime.Serialization;

namespace System.Runtime.InteropServices;

[Serializable]
public class COMException : ExternalException
{
	public COMException()
	{
	}

	public COMException(string message, Exception inner)
	{
	}

	protected COMException(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
