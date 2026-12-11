using System.IO;
using Utf8Json;

namespace SYBO.Auth.Meta;

public class AuthJson
{
	private static readonly IJsonFormatterResolver _resolver;

	public static T Deserialize<T>(string value)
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

	public static S Serialize<T, S>(T value, S stream, bool rewind = false) where S : Stream
	{
		return null;
	}
}
