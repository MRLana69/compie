using SYBO.Tower;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Tower;

public sealed class DefaultTowerService_PinnedGamedataFormatter : IJsonFormatter<DefaultTowerService.PinnedGamedata>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, DefaultTowerService.PinnedGamedata value, IJsonFormatterResolver formatterResolver)
	{
	}

	public DefaultTowerService.PinnedGamedata Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
