using UnityEngine;
using Utf8Json.Internal;

namespace Utf8Json.Unity;

public sealed class QuaternionFormatter : IJsonFormatter<Quaternion>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, Quaternion value, IJsonFormatterResolver formatterResolver)
	{
	}

	public Quaternion Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
