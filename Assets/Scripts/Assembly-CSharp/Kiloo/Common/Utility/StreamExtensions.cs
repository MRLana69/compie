using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class StreamExtensions
	{
		public static int CopyTo([NotNull] this Stream stream, [NotNull] Stream destination)
		{
			return 0;
		}

		public static void ReadFully([NotNull] this Stream s, [NotNull] byte[] buffer)
		{
		}

		public static void ReadFully([NotNull] this Stream s, [NotNull] byte[] buffer, int offset, int count)
		{
		}

		[NotNull]
		public static byte[] ReadAllBytes([NotNull] this Stream stream)
		{
			return null;
		}

		public static int ReadInt32(this Stream inputStream)
		{
			return 0;
		}

		public static void WriteInt32(this Stream outputStream, int value)
		{
		}

		public static object ReadTamperProofData([NotNull] this Stream inputStream, [NotNull] ReadDataFunc readDataFunc, byte[] saltBytes = null)
		{
			return null;
		}

		public static void WriteTamperProofData([NotNull] this Stream outputStream, [NotNull] WriteDataFunc writeDataFunc, byte[] saltBytes = null)
		{
		}
	}
}
