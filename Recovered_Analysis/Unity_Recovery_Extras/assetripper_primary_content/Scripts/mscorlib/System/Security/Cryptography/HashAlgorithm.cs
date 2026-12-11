using System.IO;

namespace System.Security.Cryptography;

public abstract class HashAlgorithm : IDisposable, ICryptoTransform
{
	protected int HashSizeValue;

	protected internal byte[] HashValue;

	protected int State;

	private bool m_bDisposed;

	public virtual int HashSize => 0;

	public virtual byte[] Hash => null;

	public virtual int InputBlockSize => 0;

	public virtual int OutputBlockSize => 0;

	public virtual bool CanTransformMultipleBlocks => false;

	public virtual bool CanReuseTransform => false;

	public static HashAlgorithm Create()
	{
		return null;
	}

	public static HashAlgorithm Create(string hashName)
	{
		return null;
	}

	public byte[] ComputeHash(Stream inputStream)
	{
		return null;
	}

	public byte[] ComputeHash(byte[] buffer)
	{
		return null;
	}

	public byte[] ComputeHash(byte[] buffer, int offset, int count)
	{
		return null;
	}

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		return 0;
	}

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		return null;
	}

	public void Dispose()
	{
	}

	public void Clear()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public abstract void Initialize();

	protected abstract void HashCore(byte[] array, int ibStart, int cbSize);

	protected abstract byte[] HashFinal();
}
