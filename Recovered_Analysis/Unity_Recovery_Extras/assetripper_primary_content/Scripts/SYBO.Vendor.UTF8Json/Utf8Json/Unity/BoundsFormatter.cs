using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class BoundsFormatter : IJsonFormatter<Bounds>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Bounds value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Bounds Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
