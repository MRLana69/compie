using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Mono.Net.Security;

namespace System.Net;

internal class WebConnection : IDisposable
{
	private NetworkCredential ntlm_credentials;

	private bool ntlm_authenticated;

	private bool unsafe_sharing;

	private Stream networkStream;

	private Socket socket;

	private MonoTlsStream monoTlsStream;

	private WebConnectionTunnel tunnel;

	private int disposed;

	private DateTime idleSince;

	private WebOperation currentOperation;

	public ServicePoint ServicePoint { get; }

	public bool Closed => false;

	public DateTime IdleSince => default;

	internal bool NtlmAuthenticated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal NetworkCredential NtlmCredential
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool UnsafeAuthenticatedConnectionSharing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public WebConnection(ServicePoint sPoint)
	{
	}

	private bool CanReuse()
	{
		return false;
	}

	private bool CheckReusable()
	{
		return false;
	}

	private Task Connect(WebOperation operation, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<bool> CreateStream(WebOperation operation, bool reused, CancellationToken cancellationToken)
	{
		return null;
	}

	internal Task<WebRequestStream> InitConnection(WebOperation operation, CancellationToken cancellationToken)
	{
		return null;
	}

	internal static WebException GetException(WebExceptionStatus status, Exception error)
	{
		return null;
	}

	internal static bool ReadLine(byte[] buffer, ref int start, int max, ref string output)
	{
		return false;
	}

	internal bool CanReuseConnection(WebOperation operation)
	{
		return false;
	}

	private bool PrepareSharingNtlm(WebOperation operation)
	{
		return false;
	}

	private void Reset()
	{
	}

	private void Close(bool reset)
	{
	}

	private void CloseSocket()
	{
	}

	public bool StartOperation(WebOperation operation, bool reused)
	{
		return false;
	}

	public bool Continue(WebOperation next)
	{
		return false;
	}

	private void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}

	private void ResetNtlm()
	{
	}
}
