using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

public class StreamContent : HttpContent
{
	private readonly Stream content;

	private readonly int bufferSize;

	private readonly CancellationToken cancellationToken;

	private readonly long startPosition;

	private bool contentCopied;

	public StreamContent(Stream content)
	{
	}

	public StreamContent(Stream content, int bufferSize)
	{
	}

	internal StreamContent(Stream content, CancellationToken cancellationToken)
	{
	}

	protected override Task<Stream> CreateContentReadStreamAsync()
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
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
