using System;
using System.Collections.Generic;
using System.Reflection;

namespace SYBO.Components.Json.Internal
{
	public static class JsonReflectionParser
	{
		private class AdvancedTypeInfo
		{
			public Type IList;

			public Type valueType;

			public ConstructorInfo sizeConstructor;

			public ConstructorInfo fallbackConstructor;

			public bool IDictionary;

			public Type keyType;

			public bool IsValueType;

			private object _emptyArray;

			public object GetEmpty()
			{
				return null;
			}
		}

		public const string DateTimeFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFF'Z'";

		public const string DateTimeFormatString2 = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'";

		[ThreadStatic]
		private static Dictionary<Type, AdvancedTypeInfo> _advancedTypeInfo;

		private static Type[] DefaultListConstructorParameters;

		public static T Deserialize<T>(object json, JsonContext context = null)
		{
			return default;
		}

		public static void DeserializeOnto<T>(T obj, JsonDict json, JsonContext context = null)
		{
		}

		public static object Deserialize(Type type, object json, JsonContext context = null)
		{
			return null;
		}

		public static object Serialize<T>(T obj, JsonContext context = null)
		{
			return null;
		}

		public static object Serialize(Type type, object obj, JsonContext context = null)
		{
			return null;
		}

		public static void CollectReferenceUnknownKeys(Type type, object value, JsonContext context, Dictionary<Type, HashSet<string>> output)
		{
		}

		private static AdvancedTypeInfo GetAdvancedTypeInfo(Type type)
		{
			return null;
		}

		public static object ReadReference(Type type, object value, JsonContext context)
		{
			return null;
		}

		public static object ReflectionDeserialize(Type objType, JsonDict json, JsonContext context)
		{
			return null;
		}

		public static void ReflectionDeserializeOnto(Type objType, object obj, JsonDict json, JsonContext context)
		{
		}

		private static void DeserializeFieldsOnto(JsonFieldInfo[] fields, object obj, JsonDict json, JsonContext context)
		{
		}

		public static void DeserializeFieldOnto(JsonFieldInfo jsonField, object obj, JsonDict json, JsonContext context)
		{
		}

		public static JsonDict ReflectionSerialize(Type type, object obj, JsonContext context)
		{
			return null;
		}

		public static void PrepareReflectionForSerialization(Type[] serializationObjectTypes)
		{
		}

		private static void PrepareReflectionRecursively(Type type, HashSet<Type> preparedClasses)
		{
		}

		private static void SerializeFieldsFrom(JsonFieldInfo[] fields, object obj, JsonDict json, JsonContext context)
		{
		}

		private static bool IsDefaultValue(object value, JsonFieldInfo fieldInfo)
		{
			return false;
		}

		private static object GetDefaultValue(Type t)
		{
			return null;
		}

		private static bool NeedsFileReference(JsonFieldInfo field)
		{
			return false;
		}

		private static void CreateFileReference(object obj, JsonFieldInfo field, JsonContext context)
		{
		}

		private static object RecursiveWriteValue(object value, Type ft, JsonFieldInfo field, JsonContext context)
		{
			return null;
		}

		private static string GetKey(object obj, Type type, JsonFieldInfo containingField)
		{
			return null;
		}

		private static JsonDict RecursiveWriteObject(object obj, JsonContext context)
		{
			return null;
		}

		private static object RecursiveReadValue(Type type, object value, JsonContext context)
		{
			return null;
		}

		private static object ConvertOrDefault<T>(object value)
		{
			return null;
		}

		private static object DictionaryResolveKey(string key, Type type, JsonContext context)
		{
			return null;
		}

		private static void RecursiveReadField(object obj, JsonFieldInfo field, object jsonValue, JsonContext context)
		{
		}

		private static object RecursiveReadObject(Type objType, JsonDict json, JsonContext context)
		{
			return null;
		}

		private static object ParseEnum(object value, Type type, out bool success)
		{
			success = default;
			return null;
		}

		private static object GetEnumIntValue(int value, Type type)
		{
			return null;
		}
	}
}
