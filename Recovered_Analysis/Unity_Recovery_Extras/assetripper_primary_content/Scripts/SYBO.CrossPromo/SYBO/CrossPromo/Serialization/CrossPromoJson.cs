using Utf8Json;

namespace SYBO.CrossPromo.Serialization;

public class CrossPromoJson
{
	private static readonly IJsonFormatterResolver _resolver;

	public static T Deserialize<T>(string value)
	{
		return default;
	}

	public static string Serialize<T>(T value)
	{
		return null;
	}
}
