using System.Collections;

namespace System.Runtime.Serialization;

public sealed class SerializationObjectManager
{
	private Hashtable m_objectSeenTable;

	private SerializationEventHandler m_onSerializedHandler;

	private StreamingContext m_context;

	public SerializationObjectManager(StreamingContext context)
	{
	}

	public void RegisterObject(object obj)
	{
	}

	public void RaiseOnSerializedEvent()
	{
	}

	private void AddOnSerialized(object obj)
	{
	}
}
