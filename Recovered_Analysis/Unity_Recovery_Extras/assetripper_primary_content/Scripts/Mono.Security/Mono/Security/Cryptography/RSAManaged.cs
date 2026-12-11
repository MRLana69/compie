using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Mono.Math;

namespace Mono.Security.Cryptography;

public class RSAManaged : RSA
{
	public delegate void KeyGeneratedEventHandler(object sender, EventArgs e);

	private bool isCRTpossible;

	private bool keypairGenerated;

	private bool m_disposed;

	private BigInteger d;

	private BigInteger p;

	private BigInteger q;

	private BigInteger dp;

	private BigInteger dq;

	private BigInteger qInv;

	private BigInteger n;

	private BigInteger e;

	[CompilerGenerated]
	private KeyGeneratedEventHandler KeyGenerated;

	public bool PublicOnly => false;

	private void GenerateKeyPair()
	{
	}

	public override RSAParameters ExportParameters(bool includePrivateParameters)
	{
		return default;
	}

	public override void ImportParameters(RSAParameters parameters)
	{
	}

	private byte[] GetPaddedValue(BigInteger value, int length)
	{
		return null;
	}
}
