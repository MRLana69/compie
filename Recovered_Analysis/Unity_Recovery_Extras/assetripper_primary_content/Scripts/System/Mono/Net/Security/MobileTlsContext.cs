using System;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Interface;

namespace Mono.Net.Security;

internal abstract class MobileTlsContext : IDisposable
{
	private MobileAuthenticatedStream parent;

	private bool serverMode;

	private string targetHost;

	private string serverName;

	private SslProtocols enabledProtocols;

	private X509Certificate serverCertificate;

	private X509CertificateCollection clientCertificates;

	private bool askForClientCert;

	private Mono.Security.Interface.ICertificateValidator2 certificateValidator;

	internal MobileAuthenticatedStream Parent => null;

	public MonoTlsSettings Settings => null;

	public abstract bool IsAuthenticated { get; }

	public bool IsServer => false;

	protected string TargetHost => null;

	protected string ServerName => null;

	protected X509CertificateCollection ClientCertificates => null;

	internal X509Certificate LocalServerCertificate => null;

	internal abstract X509Certificate LocalClientCertificate { get; }

	public MobileTlsContext(MobileAuthenticatedStream parent, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert)
	{
	}

	public abstract void StartHandshake();

	public abstract bool ProcessHandshake();

	public abstract void FinishHandshake();

	public abstract (int, bool) Read(byte[] buffer, int offset, int count);

	public abstract (int, bool) Write(byte[] buffer, int offset, int count);

	public abstract void Shutdown();

	protected bool ValidateCertificate(X509Certificate leaf, X509Chain chain)
	{
		return false;
	}

	protected X509Certificate SelectClientCertificate(X509Certificate serverCertificate, string[] acceptableIssuers)
	{
		return null;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	~MobileTlsContext()
	{
	}
}
