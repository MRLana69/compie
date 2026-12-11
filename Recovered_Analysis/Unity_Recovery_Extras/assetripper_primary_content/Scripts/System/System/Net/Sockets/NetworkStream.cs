using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Sockets;

public class NetworkStream : Stream
{
	private Socket m_StreamSocket;

	private bool m_Readable;

	private bool m_Writeable;

	private bool m_OwnsSocket;

	private int m_CloseTimeout;

	private bool m_CleanedUp;

	private int m_CurrentReadTimeout;

	private int m_CurrentWriteTimeout;

	internal Socket InternalSocket => null;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override int ReadTimeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override int WriteTimeout => 0;

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public NetworkStream(Socket socket)
	{
	}

	public NetworkStream(Socket socket, bool ownsSocket)
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	internal void InitNetworkStream(Socket socket, FileAccess Access)
	{
	}

	public override int Read([In][Out] byte[] buffer, int offset, int size)
	{
		return 0;
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	~NetworkStream()
	{
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override void Flush()
	{
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public override void SetLength(long value)
	{
	}

	internal void SetSocketTimeoutOption(SocketShutdown mode, int timeout, bool silent)
	{
	}
}
