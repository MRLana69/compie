using System.IO;
using Utf8Json;

namespace SYBO.Addressables;

public class AddressablesJson
{
	private static readonly IJsonFormatterResolver _resolver;

	public static T Deserialize<T>(Stream stream)
	{
		return default;
	}

	public static Stream Serialize<T>(T value, Stream stream)
	{
		return null;
	}
}
