using System.Text;

namespace System.Net.Http;

public class StringContent : ByteArrayContent
{
	public StringContent(string content)
		: base(null)
	{
	}

	public StringContent(string content, Encoding encoding, string mediaType)
		: base(null)
	{
	}

	private static byte[] GetByteArray(string content, Encoding encoding)
	{
		return null;
	}
}
