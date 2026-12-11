using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class Vector4Formatter : IJsonFormatter<Vector4>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Vector4 value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Vector4 Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
