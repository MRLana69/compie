namespace System.Security.Cryptography;

public class Rfc2898DeriveBytes : DeriveBytes
{
	private byte[] m_buffer;

	private byte[] m_salt;

	private HMACSHA1 m_hmacsha1;

	private byte[] m_password;

	private uint m_iterations;

	private uint m_block;

	private int m_startIndex;

	private int m_endIndex;

	private const int BlockSize = 20;

	public int IterationCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte[] Salt
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Rfc2898DeriveBytes(string password, int saltSize)
	{
	}

	public Rfc2898DeriveBytes(string password, int saltSize, int iterations)
	{
	}

	public Rfc2898DeriveBytes(string password, byte[] salt)
	{
	}

	public Rfc2898DeriveBytes(string password, byte[] salt, int iterations)
	{
	}

	public Rfc2898DeriveBytes(byte[] password, byte[] salt, int iterations)
	{
	}

	public override byte[] GetBytes(int cb)
	{
		return null;
	}

	public override void Reset()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void Initialize()
	{
	}

	private byte[] Func()
	{
		return null;
	}

	public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV)
	{
		return null;
	}
}
