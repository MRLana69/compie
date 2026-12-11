using System.Collections.Generic;
using System.Reflection;

namespace System.Runtime.Serialization;

internal class SerializationEvents
{
	private List<MethodInfo> m_OnSerializingMethods;

	private List<MethodInfo> m_OnSerializedMethods;

	private List<MethodInfo> m_OnDeserializingMethods;

	private List<MethodInfo> m_OnDeserializedMethods;

	internal bool HasOnSerializingEvents => false;

	private List<MethodInfo> GetMethodsWithAttribute(Type attribute, Type t)
	{
		return null;
	}

	internal SerializationEvents(Type t)
	{
	}

	internal void InvokeOnSerializing(object obj, StreamingContext context)
	{
	}

	internal void InvokeOnDeserializing(object obj, StreamingContext context)
	{
	}

	internal void InvokeOnDeserialized(object obj, StreamingContext context)
	{
	}

	internal SerializationEventHandler AddOnSerialized(object obj, SerializationEventHandler handler)
	{
		return null;
	}

	internal SerializationEventHandler AddOnDeserialized(object obj, SerializationEventHandler handler)
	{
		return null;
	}
}
