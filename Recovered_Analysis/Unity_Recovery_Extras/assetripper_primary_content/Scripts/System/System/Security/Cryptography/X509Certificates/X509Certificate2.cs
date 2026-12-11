using System.Runtime.Serialization;
using System.Text;

namespace System.Security.Cryptography.X509Certificates;

[Serializable]
public class X509Certificate2 : X509Certificate
{
	private string friendlyName;

	private static byte[] signedData;

	internal X509Certificate2Impl Impl => null;

	public DateTime NotAfter => default;

	public DateTime NotBefore => default;

	public AsymmetricAlgorithm PrivateKey => null;

	public PublicKey PublicKey => null;

	public string SerialNumber => null;

	public Oid SignatureAlgorithm => null;

	public string Thumbprint => null;

	public int Version => 0;

	public X509Certificate2()
		: base((byte[])null)
	{
	}

	public X509Certificate2(byte[] rawData)
		: base((byte[])null)
	{
	}

	protected X509Certificate2(SerializationInfo info, StreamingContext context)
		: base((byte[])null)
	{
	}

	public override void Import(byte[] rawData)
	{
	}

	[System.MonoTODO]
	public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[System.MonoTODO]
	public override void Import(byte[] rawData, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	public override void Import(string fileName)
	{
	}

	[System.MonoTODO]
	public override void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[System.MonoTODO]
	public override void Import(string fileName, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[System.MonoTODO]
	public override byte[] Export(X509ContentType contentType, string password)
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
