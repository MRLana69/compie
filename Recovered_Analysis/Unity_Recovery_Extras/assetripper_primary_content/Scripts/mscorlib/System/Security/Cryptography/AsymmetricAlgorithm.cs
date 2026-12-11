namespace System.Security.Cryptography;

public abstract class AsymmetricAlgorithm : IDisposable
{
	protected int KeySizeValue;

	protected KeySizes[] LegalKeySizesValue;

	public virtual int KeySize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual KeySizes[] LegalKeySizes => null;

	public virtual string SignatureAlgorithm => null;

	public virtual string KeyExchangeAlgorithm => null;

	public void Dispose()
	{
	}

	public void Clear()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public static AsymmetricAlgorithm Create()
	{
		return null;
	}

	public static AsymmetricAlgorithm Create(string algName)
	{
		return null;
	}

	public virtual void FromXmlString(string xmlString)
	{
	}

	public virtual string ToXmlString(bool includePrivateParameters)
	{
		return null;
	}
}
