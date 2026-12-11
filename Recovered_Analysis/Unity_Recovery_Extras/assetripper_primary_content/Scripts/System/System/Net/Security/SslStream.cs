using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Mono.Security.Interface;

namespace System.Net.Security;

public class SslStream : AuthenticatedStream
{
	private MonoTlsProvider provider;

	private IMonoSslStream impl;

	internal IMonoSslStream Impl => null;

	public override bool IsAuthenticated => false;

	public override bool CanSeek => false;

	public override bool CanRead => false;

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

	internal SslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings)
		: base(null, leaveInnerStreamOpen: false)
	{
	}

	internal static IMonoSslStream CreateMonoSslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings)
	{
		return null;
	}

	public override void SetLength(long value)
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public override void Flush()
	{
	}

	private void CheckDisposed()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}
}
