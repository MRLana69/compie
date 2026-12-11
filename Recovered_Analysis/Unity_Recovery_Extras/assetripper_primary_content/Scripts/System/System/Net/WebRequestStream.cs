using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

internal class WebRequestStream : WebConnectionStream
{
	private static byte[] crlf;

	private MemoryStream writeBuffer;

	private bool requestWritten;

	private bool allowBuffering;

	private bool sendChunked;

	private WebCompletionSource pendingWrite;

	private long totalWritten;

	private byte[] headers;

	private bool headersSent;

	private int completeRequestWritten;

	private int chunkTrailerWritten;

	public bool KeepAlive { get; }

	public override long Length => 0L;

	public override bool CanRead => false;

	public override bool CanWrite => false;

	internal bool HasWriteBuffer => false;

	internal int WriteBufferLength => 0;

	public WebRequestStream(WebConnection connection, WebOperation operation, Stream stream, WebConnectionTunnel tunnel)
		: base(null, null, null)
	{
	}

	internal BufferOffsetSize GetWriteBuffer()
	{
		return null;
	}

	private Task FinishWriting(CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task WriteAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task ProcessWrite(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	private void CheckWriteOverflow(long contentLength, long totalWritten, long size)
	{
	}

	internal Task Initialize(CancellationToken cancellationToken)
	{
		return null;
	}

	private Task SetHeadersAsync(bool setInternalLength, CancellationToken cancellationToken)
	{
		return null;
	}

	internal Task WriteRequestAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private Task WriteChunkTrailer_inner(CancellationToken cancellationToken)
	{
		return null;
	}

	private Task WriteChunkTrailer()
	{
		return null;
	}

	internal void KillBuffer()
	{
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	protected override void Close_internal(ref bool disposed)
	{
	}
}
