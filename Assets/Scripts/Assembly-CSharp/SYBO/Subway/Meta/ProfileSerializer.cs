using System.IO;
using Utf8Json;

namespace SYBO.Subway.Meta
{
	public class ProfileSerializer
	{
		private static readonly IJsonFormatterResolver InternalResolver;

		public T Deserialize<T>(Stream value)
		{
			return default;
		}

		public byte[] Serialize<T>(T data)
		{
			return null;
		}

		public string SerializeAsString<T>(T data)
		{
			return null;
		}
	}
}
