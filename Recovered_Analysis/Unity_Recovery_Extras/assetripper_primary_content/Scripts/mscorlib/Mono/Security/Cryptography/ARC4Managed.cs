using System;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

internal class ARC4Managed : RC4, ICryptoTransform, IDisposable
{
	private byte[] key;

	private byte[] state;

	private byte x;

	private byte y;

	private bool m_disposed;

	public override byte[] Key
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool CanReuseTransform => false;

	public bool CanTransformMultipleBlocks => false;

	public int InputBlockSize => 0;

	public int OutputBlockSize => 0;

	~ARC4Managed()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgvIV)
	{
		return null;
	}

	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgvIV)
	{
		return null;
	}

	public override void GenerateIV()
	{
	}

	public override void GenerateKey()
	{
	}

	private void KeySetup(byte[] key)
	{
	}

	private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount)
	{
	}

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		return 0;
	}

	private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		return 0;
	}

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		return null;
	}
}
