using SYBO.Tower;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Tower;

public sealed class ClientExperimentFormatter : IJsonFormatter<ClientExperiment>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, ClientExperiment value, IJsonFormatterResolver formatterResolver)
	{
	}

	public ClientExperiment Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
