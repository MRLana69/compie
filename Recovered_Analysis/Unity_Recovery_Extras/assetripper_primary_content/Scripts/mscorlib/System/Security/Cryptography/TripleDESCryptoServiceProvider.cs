namespace System.Security.Cryptography;

public sealed class TripleDESCryptoServiceProvider : TripleDES
{
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return null;
	}

	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return null;
	}

	public override void GenerateKey()
	{
	}

	public override void GenerateIV()
	{
	}
}
