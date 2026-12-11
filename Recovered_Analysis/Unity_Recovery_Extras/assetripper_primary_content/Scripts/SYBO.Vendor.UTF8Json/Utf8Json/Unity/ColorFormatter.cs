using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class ColorFormatter : IJsonFormatter<Color>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Color value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Color Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
