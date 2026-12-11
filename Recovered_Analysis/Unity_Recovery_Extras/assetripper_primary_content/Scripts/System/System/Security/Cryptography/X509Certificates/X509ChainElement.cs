namespace System.Security.Cryptography.X509Certificates;

public class X509ChainElement
{
	private X509Certificate2 certificate;

	private string info;

	public X509Certificate2 Certificate => null;

	internal X509ChainElement(X509Certificate2 certificate)
	{
	}
}
