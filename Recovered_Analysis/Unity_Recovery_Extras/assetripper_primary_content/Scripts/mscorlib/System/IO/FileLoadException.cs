using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class FileLoadException : IOException
{
	private string _fileName;

	private string _fusionLog;

	public override string Message => null;

	public string FusionLog => null;

	public FileLoadException()
	{
	}

	public FileLoadException(string message)
	{
	}

	private void SetMessageField()
	{
	}

	public override string ToString()
	{
		return null;
	}

	protected FileLoadException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal static string FormatFileLoadExceptionMessage(string fileName, int hResult)
	{
		return null;
	}
}
