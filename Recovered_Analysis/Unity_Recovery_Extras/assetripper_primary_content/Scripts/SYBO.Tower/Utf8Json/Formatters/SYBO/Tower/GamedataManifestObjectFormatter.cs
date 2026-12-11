using SYBO.Tower;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Tower;

public sealed class GamedataManifestObjectFormatter : IJsonFormatter<GamedataManifestObject>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, GamedataManifestObject value, IJsonFormatterResolver formatterResolver)
	{
	}

	public GamedataManifestObject Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
