using System.Security.Cryptography;

namespace SYBO.Components.Crypt
{
	public class Aes128CounterMode : SymmetricAlgorithm
	{
		private readonly byte[] _counter;

		private readonly AesManaged _aes;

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

		public Aes128CounterMode(byte[] counter)
		{
		}

		public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] ignoredParameter)
		{
			return null;
		}

		public ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] ignoredParameter, int position)
		{
			return null;
		}

		public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] ignoredParameter)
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
}
