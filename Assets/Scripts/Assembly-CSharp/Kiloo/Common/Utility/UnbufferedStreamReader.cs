using System.IO;
using System.Text;

namespace Kiloo.Common.Utility
{
	public class UnbufferedStreamReader : TextReader
	{
		private readonly BinaryReader _reader;

		private readonly bool _readerCanPeek;

		private bool _hasPeeked;

		private int _peekedCharacter;

		public UnbufferedStreamReader(Stream inputStream)
		{
		}

		public UnbufferedStreamReader(Stream inputStream, Encoding encoding)
		{
		}

		public override int Peek()
		{
			return 0;
		}

		public override int Read()
		{
			return 0;
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
