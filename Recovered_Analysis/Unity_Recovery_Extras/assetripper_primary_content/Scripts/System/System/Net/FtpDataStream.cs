using System.IO;

namespace System.Net;

internal class FtpDataStream : Stream, IDisposable
{
	private delegate void WriteDelegate(byte[] buffer, int offset, int size);

	private delegate int ReadDelegate(byte[] buffer, int offset, int size);

	private FtpWebRequest request;

	private Stream networkStream;

	private bool disposed;

	private bool isRead;

	private int totalRead;

	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override bool CanSeek => false;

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

	internal FtpDataStream(FtpWebRequest request, Stream stream, bool isRead)
	{
	}

	public override void Close()
	{
	}

	public override void Flush()
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	private int ReadInternal(byte[] buffer, int offset, int size)
	{
		return 0;
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		return 0;
	}

	private void WriteInternal(byte[] buffer, int offset, int size)
	{
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
	}

	~FtpDataStream()
	{
	}

	void IDisposable.Dispose()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void CheckDisposed()
	{
	}
}
