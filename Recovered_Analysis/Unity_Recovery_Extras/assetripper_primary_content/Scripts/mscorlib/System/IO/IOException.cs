using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class IOException : SystemException
{
	[NonSerialized]
	private string _maybeFullPath;

	public IOException()
	{
	}

	public IOException(string message)
	{
	}

	public IOException(string message, int hresult)
	{
	}

	internal IOException(string message, int hresult, string maybeFullPath)
	{
	}

	public IOException(string message, Exception innerException)
	{
	}

	protected IOException(SerializationInfo info, StreamingContext context)
	{
	}
}
