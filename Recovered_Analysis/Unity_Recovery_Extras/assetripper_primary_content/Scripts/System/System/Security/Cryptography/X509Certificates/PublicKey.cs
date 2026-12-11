using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

public sealed class PublicKey
{
	private AsymmetricAlgorithm _key;

	private AsnEncodedData _keyValue;

	private AsnEncodedData _params;

	private Oid _oid;

	private static byte[] Empty;

	public AsnEncodedData EncodedKeyValue => null;

	public AsnEncodedData EncodedParameters => null;

	public AsymmetricAlgorithm Key => null;

	public Oid Oid => null;

	internal PublicKey(Mono.Security.X509.X509Certificate certificate)
	{
	}

	private static byte[] GetUnsignedBigInteger(byte[] integer)
	{
		return null;
	}

	internal static DSA DecodeDSA(byte[] rawPublicKey, byte[] rawParameters)
	{
		return null;
	}

	internal static RSA DecodeRSA(byte[] rawPublicKey)
	{
		return null;
	}
}
