using System;
using System.Collections.Generic;

namespace SYBO.Components.Json
{
	public class JsonCustomSerializerCollection
	{
		private Dictionary<Type, JsonCustomSerializer> _customSerializers;

		public int CustomSerializerCount => 0;

		public bool HasSerializer(Type type)
		{
			return false;
		}

		public JsonDict Serialize(Type type, object obj, JsonContext context)
		{
			return null;
		}

		public object Deserialize(Type type, JsonDict json, JsonContext context)
		{
			return null;
		}

		public JsonList SerializeList(Type type, object obj, JsonContext context)
		{
			return null;
		}

		public object DeserializeList(Type type, JsonList json, JsonContext context)
		{
			return null;
		}

		public void AddSerializer(Type type, JsonCustomSerializer serializer)
		{
		}

		public JsonCustomSerializerCollection Duplicate()
		{
			return null;
		}
	}
}
