using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

internal sealed class X509CertificateImplMono : X509CertificateImpl
{
	private Mono.Security.X509.X509Certificate x509;

	public override bool IsValid => false;

	public override IntPtr Handle => (IntPtr)0;

	public X509CertificateImplMono(Mono.Security.X509.X509Certificate x509)
	{
	}

	public override IntPtr GetNativeAppleCertificate()
	{
		return (IntPtr)0;
	}

	public override X509CertificateImpl Clone()
	{
		return null;
	}

	public override string GetIssuerName(bool legacyV1Mode)
	{
		return null;
	}

	public override string GetSubjectName(bool legacyV1Mode)
	{
		return null;
	}

	public override byte[] GetRawCertData()
	{
		return null;
	}

	protected override byte[] GetCertHash(bool lazy)
	{
		return null;
	}

	public override DateTime GetValidFrom()
	{
		return default;
	}

	public override DateTime GetValidUntil()
	{
		return default;
	}

	public override bool Equals(X509CertificateImpl other, out bool result)
	{
		result = default;
		return false;
	}

	public override string GetKeyAlgorithm()
	{
		return null;
	}

	public override byte[] GetKeyAlgorithmParameters()
	{
		return null;
	}

	public override byte[] GetPublicKey()
	{
		return null;
	}

	public override byte[] GetSerialNumber()
	{
		return null;
	}

	public override byte[] Export(X509ContentType contentType, byte[] password)
	{
		return null;
	}

	public override string ToString(bool full)
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
	}
}
