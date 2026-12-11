using System.Collections.Generic;

namespace System.Security.Cryptography.X509Certificates;

internal class X509CertificateImplCollection : IDisposable
{
	private List<System.Security.Cryptography.X509Certificates.X509CertificateImpl> list;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public System.Security.Cryptography.X509Certificates.X509CertificateImpl get_Item(int index)
	{
		return null;
	}

	public X509CertificateImplCollection()
	{
	}

	private X509CertificateImplCollection(X509CertificateImplCollection other)
	{
	}

	public void Add(System.Security.Cryptography.X509Certificates.X509CertificateImpl impl, bool takeOwnership)
	{
	}

	public X509CertificateImplCollection Clone()
	{
		return null;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	~X509CertificateImplCollection()
	{
	}
}
