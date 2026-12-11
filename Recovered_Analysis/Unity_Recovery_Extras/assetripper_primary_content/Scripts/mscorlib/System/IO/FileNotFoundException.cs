using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class FileNotFoundException : IOException
{
	private string _fileName;

	private string _fusionLog;

	public override string Message => null;

	public string FusionLog => null;

	public FileNotFoundException()
	{
	}

	public FileNotFoundException(string message)
	{
	}

	public FileNotFoundException(string message, string fileName)
	{
	}

	private void SetMessageField()
	{
	}

	public override string ToString()
	{
		return null;
	}

	protected FileNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
