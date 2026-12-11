namespace System.Security.Cryptography;

public abstract class Aes : SymmetricAlgorithm
{
	private static KeySizes[] s_legalBlockSizes;

	private static KeySizes[] s_legalKeySizes;

	public new static Aes Create()
	{
		return null;
	}

	public new static Aes Create(string algorithmName)
	{
		return null;
	}
}
