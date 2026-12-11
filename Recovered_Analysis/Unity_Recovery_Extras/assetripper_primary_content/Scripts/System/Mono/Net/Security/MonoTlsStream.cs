using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Mono.Security.Interface;

namespace Mono.Net.Security;

internal class MonoTlsStream
{
	private readonly MonoTlsProvider provider;

	private readonly NetworkStream networkStream;

	private readonly HttpWebRequest request;

	private readonly MonoTlsSettings settings;

	private IMonoSslStream sslStream;

	private WebExceptionStatus status;

	internal HttpWebRequest Request => null;

	internal WebExceptionStatus ExceptionStatus => WebExceptionStatus.Success;

	internal bool CertificateValidationFailed { get; set; }

	public MonoTlsStream(HttpWebRequest request, NetworkStream networkStream)
	{
	}

	internal Task<Stream> CreateStream(WebConnectionTunnel tunnel, CancellationToken cancellationToken)
	{
		return null;
	}
}
