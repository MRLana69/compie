using System;
using System.IO;
using System.Net.Security;
using System.Runtime.ExceptionServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Mono.Security.Interface;

namespace Mono.Net.Security;

internal abstract class MobileAuthenticatedStream : AuthenticatedStream, IMonoSslStream, IDisposable
{
	private enum OperationType
	{
		Read = 0,
		Write = 1,
		Shutdown = 2
	}

	private MobileTlsContext xobileTlsContext;

	private ExceptionDispatchInfo lastException;

	private AsyncProtocolRequest asyncHandshakeRequest;

	private AsyncProtocolRequest asyncReadRequest;

	private AsyncProtocolRequest asyncWriteRequest;

	private BufferOffsetSize2 readBuffer;

	private BufferOffsetSize2 writeBuffer;

	private object ioLock;

	private int closeRequested;

	private bool shutdown;

	private static int uniqueNameInteger;

	private readonly SslStream SslStream;

	private static int nextId;

	internal readonly int ID;

	public MonoTlsSettings Settings { get; }

	public MonoTlsProvider Provider { get; }

	public AuthenticatedStream AuthenticatedStream => null;

	public override bool IsAuthenticated => false;

	public X509Certificate InternalLocalCertificate => null;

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

	public MobileAuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MonoTlsProvider provider)
		: base(null, leaveInnerStreamOpen: false)
	{
	}

	internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck = false)
	{
	}

	internal static Exception GetSSPIException(Exception e)
	{
		return null;
	}

	internal static Exception GetIOException(Exception e, string message)
	{
		return null;
	}

	internal ExceptionDispatchInfo SetException(Exception e)
	{
		return null;
	}

	public void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
	{
	}

	public Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
	{
		return null;
	}

	private Task ProcessAuthentication(bool runSynchronously, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool clientCertRequired)
	{
		return null;
	}

	protected abstract MobileTlsContext CreateContext(bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert);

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

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<int> StartOperation(OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken)
	{
		return null;
	}

	internal int InternalRead(byte[] buffer, int offset, int size, out bool outWantMore)
	{
		outWantMore = default;
		return 0;
	}

	private (int, bool) InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, byte[] buffer, int offset, int size)
	{
		return default;
	}

	internal bool InternalWrite(byte[] buffer, int offset, int size)
	{
		return false;
	}

	private bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, byte[] buffer, int offset, int size)
	{
		return false;
	}

	internal Task<int> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken)
	{
		return null;
	}

	internal Task InnerWrite(bool sync, CancellationToken cancellationToken)
	{
		return null;
	}

	internal AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status)
	{
		return AsyncOperationStatus.Initialize;
	}

	internal (int, bool) ProcessRead(BufferOffsetSize userBuffer)
	{
		return default;
	}

	internal (int, bool) ProcessWrite(BufferOffsetSize userBuffer)
	{
		return default;
	}

	protected override void Dispose(bool disposing)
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
}
