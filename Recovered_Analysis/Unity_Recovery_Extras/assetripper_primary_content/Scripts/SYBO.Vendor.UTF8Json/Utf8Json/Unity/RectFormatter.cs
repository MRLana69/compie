using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class RectFormatter : IJsonFormatter<Rect>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Rect value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Rect Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
