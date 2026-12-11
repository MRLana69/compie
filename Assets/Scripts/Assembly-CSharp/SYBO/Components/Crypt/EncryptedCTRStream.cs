using System;
using System.IO;
using System.Security.Cryptography;

namespace SYBO.Components.Crypt
{
	public class EncryptedCTRStream : Stream, IDisposable
	{
		private const int KeySize = 16;

		private const int HeaderSize = 32;

		private byte[] _counter;

		private byte[] _key;

		private AesManaged _aes;

		private Stream _stream;

		private CryptoStream _cryptoStream;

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

		~EncryptedCTRStream()
		{
		}

		public static EncryptedCTRStream WriteStream(Stream stream)
		{
			return null;
		}

		public static EncryptedCTRStream ReadStream(Stream stream)
		{
			return null;
		}

		private void SetupWrite(Stream stream)
		{
		}

		private void SetupRead(Stream stream)
		{
		}

		public new void Dispose()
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
	}
}
