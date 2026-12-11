using SYBO.Tower;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Tower;

public sealed class GamedataReferenceFormatter : IJsonFormatter<GamedataReference>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, GamedataReference value, IJsonFormatterResolver formatterResolver)
	{
	}

	public GamedataReference Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
