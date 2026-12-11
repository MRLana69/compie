using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Kiloo.Common.Serialization.Parsing
{
	internal static class BsonBinaryReaderExtensions
	{
		public static IDictionary ReadBsonObject(this BinaryReader reader, bool ignoreCase)
		{
			return null;
		}

		private static IDictionary ReadBsonObject(this BinaryReader reader, bool ignoreCase, ref int bytesRead)
		{
			return null;
		}

		private static KeyValuePair<string, object> ReadBsonProperty(this BinaryReader reader, bool ignoreCase, ref int bytesRead)
		{
			return default;
		}

		private static IList ReadBsonArray(this BinaryReader reader, bool ignoreCase, ref int bytesRead)
		{
			return null;
		}

		private static string ReadBsonString(this BinaryReader reader, ref int bytesRead)
		{
			return null;
		}

		private static string ReadBsonCString(this BinaryReader reader, ref int bytesRead)
		{
			return null;
		}
	}
}
