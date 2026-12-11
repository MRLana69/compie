using SYBO.Tower;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Tower;

public sealed class GamedataReferenceIndexFormatter : IJsonFormatter<GamedataReferenceIndex>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, GamedataReferenceIndex value, IJsonFormatterResolver formatterResolver)
	{
	}

	public GamedataReferenceIndex Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
