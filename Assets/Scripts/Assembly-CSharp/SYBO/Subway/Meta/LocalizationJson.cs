using System.IO;
using Utf8Json;

namespace SYBO.Subway.Meta
{
	public class LocalizationJson
	{
		private static readonly IJsonFormatterResolver _resolver;

		private LocalizationJson()
		{
		}

		public static T Deserialize<T>(string value)
		{
			return default;
		}

		public static T Deserialize<T>(byte[] bytes)
		{
			return default;
		}

		public static T Deserialize<T>(Stream stream)
		{
			return default;
		}

		public static string Serialize<T>(T value)
		{
			return null;
		}

		public static Stream Serialize<T>(T value, Stream stream)
		{
			return null;
		}

		public static string SerializePretty<T>(T value)
		{
			return null;
		}

		public static byte[] SerializeToBytes<T>(T value)
		{
			return null;
		}
	}
}
