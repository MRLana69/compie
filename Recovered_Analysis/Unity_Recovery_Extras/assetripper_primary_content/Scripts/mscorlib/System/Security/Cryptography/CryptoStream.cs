using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Security.Cryptography;

public class CryptoStream : Stream, IDisposable
{
	[StructLayout((LayoutKind)0, Size = 1)]
	private struct HopToThreadPoolAwaitable : INotifyCompletion
	{
		public bool IsCompleted => false;

		public HopToThreadPoolAwaitable GetAwaiter()
		{
			return default;
		}

		public void OnCompleted(Action continuation)
		{
		}

		public void GetResult()
		{
		}
	}

	private Stream _stream;

	private ICryptoTransform _Transform;

	private byte[] _InputBuffer;

	private int _InputBufferIndex;

	private int _InputBlockSize;

	private byte[] _OutputBuffer;

	private int _OutputBufferIndex;

	private int _OutputBlockSize;

	private CryptoStreamMode _transformMode;

	private bool _canRead;

	private bool _canWrite;

	private bool _finalBlockTransformed;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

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

	public bool HasFlushedFinalBlock => false;

	public CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode)
	{
	}

	public void FlushFinalBlock()
	{
	}

	public override void Flush()
	{
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public override int Read([In][Out] byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<int> ReadAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task WriteAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public void Clear()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void InitializeBuffer()
	{
	}
}
