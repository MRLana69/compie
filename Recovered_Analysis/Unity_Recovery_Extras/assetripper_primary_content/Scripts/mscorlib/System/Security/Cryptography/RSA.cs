using System.IO;

namespace System.Security.Cryptography;

public abstract class RSA : AsymmetricAlgorithm
{
	public override string KeyExchangeAlgorithm => null;

	public override string SignatureAlgorithm => null;

	public new static RSA Create()
	{
		return null;
	}

	public new static RSA Create(string algName)
	{
		return null;
	}

	public virtual byte[] Encrypt(byte[] data, RSAEncryptionPadding padding)
	{
		return null;
	}

	public virtual byte[] Decrypt(byte[] data, RSAEncryptionPadding padding)
	{
		return null;
	}

	public virtual byte[] SignHash(byte[] hash, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return null;
	}

	public virtual bool VerifyHash(byte[] hash, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return false;
	}

	protected virtual byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm)
	{
		return null;
	}

	protected virtual byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm)
	{
		return null;
	}

	public byte[] SignData(byte[] data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return null;
	}

	public virtual byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return null;
	}

	public virtual byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return null;
	}

	public bool VerifyData(byte[] data, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return false;
	}

	public virtual bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return false;
	}

	public bool VerifyData(Stream data, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		return false;
	}

	private static Exception DerivedClassMustOverride()
	{
		return null;
	}

	internal static Exception HashAlgorithmNameNullOrEmpty()
	{
		return null;
	}

	public virtual byte[] DecryptValue(byte[] rgb)
	{
		return null;
	}

	public virtual byte[] EncryptValue(byte[] rgb)
	{
		return null;
	}

	public override void FromXmlString(string xmlString)
	{
	}

	public override string ToXmlString(bool includePrivateParameters)
	{
		return null;
	}

	public abstract RSAParameters ExportParameters(bool includePrivateParameters);

	public abstract void ImportParameters(RSAParameters parameters);
}
