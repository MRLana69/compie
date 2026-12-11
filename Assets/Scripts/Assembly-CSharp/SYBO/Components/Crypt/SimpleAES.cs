using System.Security.Cryptography;

namespace SYBO.Components.Crypt
{
	public class SimpleAES : ICrypt
	{
		private const int KIVLength = 16;

		private Aes _aes;

		public SimpleAES(byte[] key)
		{
		}

		public static byte[] GenerateKey()
		{
			return null;
		}

		public string Encrypt(string unencrypted)
		{
			return null;
		}

		public string Decrypt(string encrypted)
		{
			return null;
		}

		public byte[] Encrypt(byte[] buffer)
		{
			return null;
		}

		public byte[] Decrypt(byte[] buffer)
		{
			return null;
		}

		private static byte[] Transform(byte[] buffer, ICryptoTransform transform)
		{
			return null;
		}
	}
}
