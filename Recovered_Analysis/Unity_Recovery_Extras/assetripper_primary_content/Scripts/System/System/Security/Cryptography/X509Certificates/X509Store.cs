using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

public sealed class X509Store
{
	private X509Certificate2Collection list;

	private Mono.Security.X509.X509Store store;

	public void Close()
	{
	}
}
