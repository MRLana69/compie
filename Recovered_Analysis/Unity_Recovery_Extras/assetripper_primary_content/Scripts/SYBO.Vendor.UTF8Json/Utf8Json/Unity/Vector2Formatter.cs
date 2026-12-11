using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class Vector2Formatter : IJsonFormatter<Vector2>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Vector2 value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Vector2 Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
