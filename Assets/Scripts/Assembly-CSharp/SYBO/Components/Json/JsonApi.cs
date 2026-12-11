using System;
using System.Text;

namespace SYBO.Components.Json
{
	public class JsonApi
	{
		private static string INDENT_STRING;

		public static int BuilderCapacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static T Deserialize<T>(string json, JsonContext context = null)
		{
			return default;
		}

		public static object Deserialize(string json, Type type, JsonContext context = null)
		{
			return null;
		}

		public static string Serialize<T>(T obj, JsonContext context = null)
		{
			return null;
		}

		public static string Serialize(object obj, Type type, JsonContext context = null)
		{
			return null;
		}

		public static object DeserializeDom(string json)
		{
			return null;
		}

		public static string SerializeDom(object json, JsonContext context = null)
		{
			return null;
		}

		public static T ReflectionDeserializeDom<T>(object jsonobj, JsonContext context = null)
		{
			return default;
		}

		public static object ReflectionDeserializeDom(Type type, object jsonobj, JsonContext context = null)
		{
			return null;
		}

		public static object ReflectionSerializeDom<T>(T data, JsonContext context = null)
		{
			return null;
		}

		public static object ReflectionSerializeDom(Type type, object data, JsonContext context = null)
		{
			return null;
		}

		public static object ReflectionDeserializeDomAsType(Type objType, JsonDict json, JsonContext context = null)
		{
			return null;
		}

		public static JsonDict ReflectionSerializeDomAsType(Type objType, object obj, JsonContext context = null)
		{
			return null;
		}

		public static bool LastDecodeSuccessful()
		{
			return false;
		}

		public static int GetLastErrorIndex()
		{
			return 0;
		}

		public static string GetLastErrorSnippet()
		{
			return null;
		}

		public static void PrepareReflectionForSerialization(params Type[] serializationObjectTypes)
		{
		}

		public static string BeautifyJson(string json)
		{
			return null;
		}

		private static void FormatJsonAppendNewLine(bool quoted, StringBuilder sb, int indent)
		{
		}
	}
}
