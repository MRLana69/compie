using System;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;

namespace Mono.Security.Interface;

public interface IMonoSslStream : IDisposable
{
	bool IsAuthenticated { get; }

	bool CanRead { get; }

	bool CanWrite { get; }

	long Length { get; }

	long Position { get; }

	AuthenticatedStream AuthenticatedStream { get; }

	int ReadTimeout { get; set; }

	int WriteTimeout { get; }

	X509Certificate InternalLocalCertificate { get; }

	void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation);

	Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation);

	int Read(byte[] buffer, int offset, int count);

	void Write(byte[] buffer, int offset, int count);

	IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState);

	int EndRead(IAsyncResult asyncResult);

	IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState);

	void EndWrite(IAsyncResult asyncResult);

	Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken);

	void SetLength(long value);
}
