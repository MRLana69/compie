using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

public sealed class BufferedStream : Stream
{
	private Stream _stream;

	private byte[] _buffer;

	private readonly int _bufferSize;

	private int _readPos;

	private int _readLen;

	private int _writePos;

	private BeginEndAwaitableAdapter _beginEndAwaitable;

	private Task<int> _lastSyncCompletedReadTask;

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

	public BufferedStream(Stream stream)
	{
	}

	public BufferedStream(Stream stream, int bufferSize)
	{
	}

	private void EnsureNotClosed()
	{
	}

	private void EnsureCanSeek()
	{
	}

	private void EnsureCanRead()
	{
	}

	private void EnsureCanWrite()
	{
	}

	private void EnsureBeginEndAwaitableAllocated()
	{
	}

	private void EnsureShadowBufferAllocated()
	{
	}

	private void EnsureBufferAllocated()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Flush()
	{
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private static Task FlushAsyncInternal(CancellationToken cancellationToken, BufferedStream _this, Stream stream, int writePos, int readPos, int readLen)
	{
		return null;
	}

	private void FlushRead()
	{
	}

	private void ClearReadBufferBeforeWrite()
	{
	}

	private void FlushWrite()
	{
	}

	private Task FlushWriteAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private int ReadFromBuffer(byte[] array, int offset, int count)
	{
		return 0;
	}

	private int ReadFromBuffer(byte[] array, int offset, int count, out Exception error)
	{
		error = null;
		return 0;
	}

	public override int Read([In][Out] byte[] array, int offset, int count)
	{
		return 0;
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	private IAsyncResult BeginReadFromUnderlyingStream(byte[] buffer, int offset, int count, AsyncCallback callback, object state, int bytesAlreadySatisfied, Task semaphoreLockTask)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	private Task<int> LastSyncCompletedReadTask(int val)
	{
		return null;
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<int> ReadFromUnderlyingStreamAsync(byte[] array, int offset, int count, CancellationToken cancellationToken, int bytesAlreadySatisfied, Task semaphoreLockTask, bool useApmPattern)
	{
		return null;
	}

	public override int ReadByte()
	{
		return 0;
	}

	private void WriteToBuffer(byte[] array, ref int offset, ref int count)
	{
	}

	private void WriteToBuffer(byte[] array, ref int offset, ref int count, out Exception error)
	{
		error = null;
	}

	public override void Write(byte[] array, int offset, int count)
	{
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	private IAsyncResult BeginWriteToUnderlyingStream(byte[] buffer, int offset, int count, AsyncCallback callback, object state, Task semaphoreLockTask)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task WriteToUnderlyingStreamAsync(byte[] array, int offset, int count, CancellationToken cancellationToken, Task semaphoreLockTask, bool useApmPattern)
	{
		return null;
	}

	public override void WriteByte(byte value)
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}
}
