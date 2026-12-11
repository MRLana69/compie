using SYBO.Tower;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Tower;

public sealed class GamedataManifestFormatter : IJsonFormatter<GamedataManifest>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, GamedataManifest value, IJsonFormatterResolver formatterResolver)
	{
	}

	public GamedataManifest Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
