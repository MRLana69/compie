using System.Text;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

internal class X509Certificate2ImplMono : X509Certificate2Impl
{
	private bool _archived;

	private X509ExtensionCollection _extensions;

	private PublicKey _publicKey;

	private X500DistinguishedName issuer_name;

	private X500DistinguishedName subject_name;

	private Oid signature_algorithm;

	private X509CertificateImplCollection intermediateCerts;

	private Mono.Security.X509.X509Certificate _cert;

	private static string empty_error;

	private static byte[] commonName;

	private static byte[] email;

	private static byte[] signedData;

	public override bool IsValid => false;

	public override IntPtr Handle => (IntPtr)0;

	public override AsymmetricAlgorithm PrivateKey => null;

	public override PublicKey PublicKey => null;

	public override Oid SignatureAlgorithm => null;

	public override int Version => 0;

	internal override X509CertificateImplCollection IntermediateCertificates => null;

	public override IntPtr GetNativeAppleCertificate()
	{
		return (IntPtr)0;
	}

	private X509Certificate2ImplMono(Mono.Security.X509.X509Certificate cert)
	{
	}

	private X509Certificate2ImplMono(X509Certificate2ImplMono other)
	{
	}

	public override System.Security.Cryptography.X509Certificates.X509CertificateImpl Clone()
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

	public override bool Equals(System.Security.Cryptography.X509Certificates.X509CertificateImpl other, out bool result)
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

	public X509Certificate2ImplMono()
	{
	}

	private Mono.Security.X509.X509Certificate ImportPkcs12(byte[] rawData, string password)
	{
		return null;
	}

	[System.MonoTODO]
	public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[System.MonoTODO]
	public override byte[] Export(X509ContentType contentType, string password)
	{
		return null;
	}

	private byte[] ExportPkcs12(string password)
	{
		return null;
	}

	public override void Reset()
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override string ToString(bool verbose)
	{
		return null;
	}

	private static void AppendBuffer(StringBuilder sb, byte[] buffer)
	{
	}
}
