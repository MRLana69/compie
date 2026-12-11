namespace System.Security.Cryptography.X509Certificates;

internal abstract class X509CertificateImpl : IDisposable
{
	private byte[] cachedCertificateHash;

	public abstract bool IsValid { get; }

	public abstract IntPtr Handle { get; }

	public abstract IntPtr GetNativeAppleCertificate();

	protected void ThrowIfContextInvalid()
	{
	}

	public abstract X509CertificateImpl Clone();

	public abstract string GetIssuerName(bool legacyV1Mode);

	public abstract string GetSubjectName(bool legacyV1Mode);

	public abstract byte[] GetRawCertData();

	public abstract DateTime GetValidFrom();

	public abstract DateTime GetValidUntil();

	public byte[] GetCertHash()
	{
		return null;
	}

	protected abstract byte[] GetCertHash(bool lazy);

	public override int GetHashCode()
	{
		return 0;
	}

	public abstract bool Equals(X509CertificateImpl other, out bool result);

	public abstract string GetKeyAlgorithm();

	public abstract byte[] GetKeyAlgorithmParameters();

	public abstract byte[] GetPublicKey();

	public abstract byte[] GetSerialNumber();

	public abstract byte[] Export(X509ContentType contentType, byte[] password);

	public abstract string ToString(bool full);

	public override bool Equals(object obj)
	{
		return false;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	~X509CertificateImpl()
	{
	}
}
