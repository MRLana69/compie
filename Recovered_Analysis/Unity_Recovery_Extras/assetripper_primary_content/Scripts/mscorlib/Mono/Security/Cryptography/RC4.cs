using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

internal abstract class RC4 : SymmetricAlgorithm
{
	private static KeySizes[] s_legalBlockSizes;

	private static KeySizes[] s_legalKeySizes;

	public override byte[] IV
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RC4()
	{
	}

	public new static RC4 Create()
	{
		return null;
	}
}
