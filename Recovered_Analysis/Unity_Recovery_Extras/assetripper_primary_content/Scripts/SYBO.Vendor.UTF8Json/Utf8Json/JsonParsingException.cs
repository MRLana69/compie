using System;

namespace Utf8Json;

public class JsonParsingException : Exception
{
	private WeakReference underyingBytes;

	private int limit;

	private int Offset { set; }

	public string ActualChar { set; }

	public JsonParsingException(string message)
	{
	}

	public JsonParsingException(string message, byte[] underlyingBytes, int offset, int limit, string actualChar)
	{
	}
}
