using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

internal class WebResponseStream : WebConnectionStream
{
	private BufferOffsetSize readBuffer;

	private long contentLength;

	private long totalRead;

	private bool nextReadCalled;

	private int stream_length;

	private WebCompletionSource pendingRead;

	private object locker;

	private int nestedRead;

	private bool read_eof;

	public WebRequestStream RequestStream { get; }

	public WebHeaderCollection Headers { get; private set; }

	public HttpStatusCode StatusCode { get; private set; }

	public string StatusDescription { get; private set; }

	public Version Version { get; private set; }

	public bool KeepAlive { get; private set; }

	public override long Length => 0L;

	public override bool CanRead => false;

	public override bool CanWrite => false;

	protected bool ChunkedRead { get; private set; }

	protected MonoChunkStream ChunkStream { get; private set; }

	private bool ExpectContent => false;

	public WebResponseStream(WebRequestStream request)
		: base(null, null, null)
	{
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<(int, int)> ProcessRead(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	internal Task<int> InnerReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<int> EnsureReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	private bool CheckAuthHeader(string headerName)
	{
		return false;
	}

	private bool IsNtlmAuth()
	{
		return false;
	}

	private Task Initialize(BufferOffsetSize buffer, CancellationToken cancellationToken)
	{
		return null;
	}

	internal Task ReadAllAsync(bool resending, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task WriteAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return null;
	}

	protected override void Close_internal(ref bool disposed)
	{
	}

	private WebException GetReadException(WebExceptionStatus status, Exception error, string where)
	{
		return null;
	}

	internal Task InitReadAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private bool GetResponse(BufferOffsetSize buffer, ref int pos, ref ReadState state)
	{
		return false;
	}
}
