using System;
using System.Collections.Generic;
using System.IO;

namespace Kiloo.Common.HTTP.Internal
{
	[Obsolete]
	internal class SocketsResponse : Response
	{
		private readonly object _chunksLock;

		private List<byte[]> _chunks;

		public SocketsResponse()
			: base(0, null, null, null)
		{
		}

		private string ReadHeaderLine(Stream stream)
		{
			return null;
		}

		private bool ReadHeader(Stream stream, out string key, out string value)
		{
			key = null;
			value = null;
			return false;
		}

		public byte[] TakeChunk()
		{
			return null;
		}

		public void ReadFromStream(Stream inputStream, bool ignoreContentMd5 = false)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void LogVerbose(string msg)
		{
		}
	}
}
