using System.IO;
using System.Threading.Tasks;

namespace System.Net.Http;

public class ByteArrayContent : HttpContent
{
	private readonly byte[] content;

	private readonly int offset;

	private readonly int count;

	public ByteArrayContent(byte[] content)
	{
	}

	protected override Task<Stream> CreateContentReadStreamAsync()
	{
		return null;
	}

	protected internal override Task SerializeToStreamAsync(Stream stream, TransportContext context)
	{
		return null;
	}

	protected internal override bool TryComputeLength(out long length)
	{
		length = default;
		return false;
	}
}
