using System.IO;
using System.Security.Cryptography;

namespace Kiloo.Common.Utility
{
	public class SHA1Stream : Stream
	{
		public enum Mode
		{
			Read = 0,
			Write = 1
		}

		public const int HASH_SIZE = 20;

		private const int BUFFER_SIZE = 128;

		private readonly int _bufferSize;

		private readonly Stream _stream;

		private readonly SHA1 _sha1;

		private readonly bool _canRead;

		private readonly bool _canWrite;

		private byte[] _buffer;

		private int _bufferOffset;

		private bool _hashFinalized;

		private bool _isDisposed;

		public int HashSize => 0;

		public byte[] Hash => null;

		private int availableBuffer => 0;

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

		public SHA1Stream(Stream stream, Mode mode, byte[] saltBytes, int bufferSize = 128)
		{
		}

		public void FinalizeHash()
		{
		}

		public override void Flush()
		{
		}

		private void EnsureBuffer()
		{
		}

		private void FlushBuffer()
		{
		}

		private void TransformBytes(byte[] buffer, int offset, int count)
		{
		}

		private void TransformByte(byte value)
		{
		}

		public override int ReadByte()
		{
			return 0;
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override void WriteByte(byte value)
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override void SetLength(long value)
		{
		}
	}
}
