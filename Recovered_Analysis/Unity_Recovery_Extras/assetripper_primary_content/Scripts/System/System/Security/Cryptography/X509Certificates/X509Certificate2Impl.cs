namespace System.Security.Cryptography.X509Certificates;

internal abstract class X509Certificate2Impl : System.Security.Cryptography.X509Certificates.X509CertificateImpl
{
	public abstract AsymmetricAlgorithm PrivateKey { get; }

	public abstract PublicKey PublicKey { get; }

	public abstract Oid SignatureAlgorithm { get; }

	public abstract int Version { get; }

	internal abstract X509CertificateImplCollection IntermediateCertificates { get; }

	public abstract void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags);

	public abstract byte[] Export(X509ContentType contentType, string password);

	public abstract void Reset();
}
