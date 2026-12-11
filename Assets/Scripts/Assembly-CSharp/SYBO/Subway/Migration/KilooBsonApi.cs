using System.IO;

namespace SYBO.Subway.Migration
{
	public class KilooBsonApi
	{
		public const int HASH_SIZE = 20;

		public static T DeserializeBase64GZippedResponse<T>(string base64encoded)
		{
			return default;
		}

		public static T DeserializeFile<T>(Stream s)
		{
			return default;
		}

		public static T Deserialize<T>(BinaryReader r)
		{
			return default;
		}

		public static string ReadHash(BinaryReader r)
		{
			return null;
		}

		public static string FormatHash(byte[] input)
		{
			return null;
		}
	}
}
