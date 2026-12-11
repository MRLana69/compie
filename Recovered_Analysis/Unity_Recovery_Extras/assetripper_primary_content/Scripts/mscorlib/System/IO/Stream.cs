using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public abstract class Stream : MarshalByRefObject, IDisposable
{
	private struct ReadWriteParameters
	{
		internal byte[] Buffer;

		internal int Offset;

		internal int Count;
	}

	private sealed class ReadWriteTask : Task<int>, ITaskCompletionAction
	{
		internal readonly bool _isRead;

		internal Stream _stream;

		internal byte[] _buffer;

		internal int _offset;

		internal int _count;

		private AsyncCallback _callback;

		private ExecutionContext _context;

		private static ContextCallback s_invokeAsyncCallback;

		internal void ClearBeginState()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public ReadWriteTask(bool isRead, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback)
		{
		}

		private static void InvokeAsyncCallback(object completedTask)
		{
		}

		void ITaskCompletionAction.Invoke(Task completingTask)
		{
		}
	}

	[Serializable]
	private sealed class NullStream : Stream
	{
		private static Task<int> s_nullReadTask;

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

		internal NullStream()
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

		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		public override void EndWrite(IAsyncResult asyncResult)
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

		public override int ReadByte()
		{
			return 0;
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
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

		public override void SetLength(long length)
		{
		}
	}

	internal sealed class SynchronousAsyncResult : IAsyncResult
	{
		private readonly object _stateObject;

		private readonly bool _isWrite;

		private ManualResetEvent _waitHandle;

		private ExceptionDispatchInfo _exceptionInfo;

		private bool _endXxxCalled;

		private int _bytesRead;

		public bool IsCompleted => false;

		public WaitHandle AsyncWaitHandle => null;

		public object AsyncState => null;

		public bool CompletedSynchronously => false;

		internal SynchronousAsyncResult(int bytesRead, object asyncStateObject)
		{
		}

		internal SynchronousAsyncResult(object asyncStateObject)
		{
		}

		internal SynchronousAsyncResult(Exception ex, object asyncStateObject, bool isWrite)
		{
		}

		internal void ThrowIfError()
		{
		}

		internal static int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		internal static void EndWrite(IAsyncResult asyncResult)
		{
		}
	}

	public static readonly Stream Null;

	[NonSerialized]
	private ReadWriteTask _activeReadWriteTask;

	[NonSerialized]
	private SemaphoreSlim _asyncActiveSemaphore;

	public abstract bool CanRead { get; }

	public abstract bool CanSeek { get; }

	public abstract bool CanWrite { get; }

	public abstract long Length { get; }

	public abstract long Position { get; set; }

	public virtual int ReadTimeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual int WriteTimeout => 0;

	internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized()
	{
		return null;
	}

	public Task CopyToAsync(Stream destination)
	{
		return null;
	}

	public Task CopyToAsync(Stream destination, int bufferSize)
	{
		return null;
	}

	public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task CopyToAsyncInternal(Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		return null;
	}

	public void CopyTo(Stream destination)
	{
	}

	public virtual void CopyTo(Stream destination, int bufferSize)
	{
	}

	private void InternalCopyTo(Stream destination, int bufferSize)
	{
	}

	public virtual void Close()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public abstract void Flush();

	public Task FlushAsync()
	{
		return null;
	}

	public virtual Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
	{
		return null;
	}

	public virtual int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public Task<int> ReadAsync(byte[] buffer, int offset, int count)
	{
		return null;
	}

	public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count)
	{
		return null;
	}

	public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
	{
		return null;
	}

	private void RunReadWriteTaskWhenReady(Task asyncWaiter, ReadWriteTask readWriteTask)
	{
	}

	private void RunReadWriteTask(ReadWriteTask readWriteTask)
	{
	}

	public virtual void EndWrite(IAsyncResult asyncResult)
	{
	}

	public Task WriteAsync(byte[] buffer, int offset, int count)
	{
		return null;
	}

	public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task BeginEndWriteAsync(byte[] buffer, int offset, int count)
	{
		return null;
	}

	public abstract long Seek(long offset, SeekOrigin origin);

	public abstract void SetLength(long value);

	public abstract int Read([In][Out] byte[] buffer, int offset, int count);

	public virtual int ReadByte()
	{
		return 0;
	}

	public abstract void Write(byte[] buffer, int offset, int count);

	public virtual void WriteByte(byte value)
	{
	}

	internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	internal static int BlockingEndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	internal static void BlockingEndWrite(IAsyncResult asyncResult)
	{
	}
}
