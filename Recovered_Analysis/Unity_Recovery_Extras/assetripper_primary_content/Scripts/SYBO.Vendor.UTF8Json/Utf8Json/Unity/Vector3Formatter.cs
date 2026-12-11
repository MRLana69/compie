using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class Vector3Formatter : IJsonFormatter<Vector3>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Vector3 value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Vector3 Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
