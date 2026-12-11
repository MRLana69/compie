using System.IO;
using System.Security.Cryptography;

namespace Mono.Security.Authenticode;

internal class AuthenticodeBase
{
	private byte[] fileblock;

	private FileStream fs;

	private int blockNo;

	private int blockLength;

	private int peOffset;

	private int dirSecurityOffset;

	private int dirSecuritySize;

	private int coffSymbolTableOffset;

	internal int PEOffset => 0;

	internal void Open(string filename)
	{
	}

	internal void Close()
	{
	}

	internal void ReadFirstBlock()
	{
	}

	internal int ProcessFirstBlock()
	{
		return 0;
	}

	internal byte[] GetSecurityEntry()
	{
		return null;
	}

	internal byte[] GetHash(HashAlgorithm hash)
	{
		return null;
	}
}
