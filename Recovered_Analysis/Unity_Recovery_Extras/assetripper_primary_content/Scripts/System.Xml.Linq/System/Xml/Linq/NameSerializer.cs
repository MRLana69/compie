using System.Runtime.Serialization;

namespace System.Xml.Linq;

[Serializable]
internal sealed class NameSerializer : IObjectReference, ISerializable
{
	private string expandedName;

	private NameSerializer(SerializationInfo info, StreamingContext context)
	{
	}

	object IObjectReference.GetRealObject(StreamingContext context)
	{
		return null;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
