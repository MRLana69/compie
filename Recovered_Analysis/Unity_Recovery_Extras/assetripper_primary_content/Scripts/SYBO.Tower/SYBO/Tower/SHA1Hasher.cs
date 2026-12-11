using System.IO;
using System.Security.Cryptography;

namespace SYBO.Tower;

public class SHA1Hasher : Stream
{
	private readonly Stream _stream;

	private readonly HashAlgorithm _algo;

	private string _hash;

	public string Hash => null;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public SHA1Hasher(Stream stream)
	{
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public byte[] GetHash(byte[] passphraseBytes)
	{
		return null;
	}

	public byte[] GetHash()
	{
		return null;
	}

	public string GetStringHash()
	{
		return null;
	}
}
