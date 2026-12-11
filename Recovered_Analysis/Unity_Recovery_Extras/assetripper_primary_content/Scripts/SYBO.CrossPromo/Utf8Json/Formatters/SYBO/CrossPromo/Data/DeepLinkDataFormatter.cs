using SYBO.CrossPromo.Data;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.CrossPromo.Data;

public sealed class DeepLinkDataFormatter : IJsonFormatter<DeepLinkData>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, DeepLinkData value, IJsonFormatterResolver formatterResolver)
	{
	}

	public DeepLinkData Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
