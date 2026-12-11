namespace System.Security.Cryptography.X509Certificates;

public sealed class X509ChainPolicy
{
	private OidCollection apps;

	private OidCollection cert;

	private X509CertificateCollection store;

	private X509Certificate2Collection store2;

	private X509RevocationFlag rflag;

	private X509RevocationMode mode;

	private TimeSpan timeout;

	private X509VerificationFlags vflags;

	private DateTime vtime;

	public X509ChainPolicy()
	{
	}

	internal X509ChainPolicy(X509CertificateCollection store)
	{
	}

	public void Reset()
	{
	}
}
