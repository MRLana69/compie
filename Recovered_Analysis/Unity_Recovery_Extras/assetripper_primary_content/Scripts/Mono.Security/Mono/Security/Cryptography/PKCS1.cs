using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

public sealed class PKCS1
{
	private static byte[] emptySHA1;

	private static byte[] emptySHA256;

	private static byte[] emptySHA384;

	private static byte[] emptySHA512;

	internal static HashAlgorithm CreateFromName(string name)
	{
		return null;
	}
}
