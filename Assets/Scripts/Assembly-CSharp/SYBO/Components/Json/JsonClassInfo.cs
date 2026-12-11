using System;
using System.Collections.Generic;
using System.Reflection;

namespace SYBO.Components.Json
{
	public class JsonClassInfo
	{
		public readonly Type type;

		public readonly JsonFieldInfo[] CachedSerializedFields;

		public readonly JsonFieldInfo[] CachedSerializedStaticFields;

		private JsonFieldInfo _keyField;

		private FieldInfo _jsonContextField;

		[ThreadStatic]
		private static Dictionary<Type, JsonClassInfo> _cachedClassInfo;

		private ConstructorInfo _constructorInfo;

		public bool TypeHasKey => false;

		public string KeySerializedName => null;

		private JsonClassInfo(Type reflectedType)
		{
		}

		public string GetKey(object obj)
		{
			return null;
		}

		public object Construct(JsonContext context)
		{
			return null;
		}

		private JsonFieldInfo[] GetJsonFields(BindingFlags fieldFlags)
		{
			return null;
		}

		public static void DiscardClassInfoCache()
		{
		}

		public static bool IsClassInfoCached(Type reflectedType)
		{
			return false;
		}

		public static JsonClassInfo GetJsonTypeReflection(Type reflectedType)
		{
			return null;
		}

		public static JsonClassInfo GetNonCachedTypeReflection(Type reflectedType)
		{
			return null;
		}

		public static string GetSerializedName(FieldInfo field)
		{
			return null;
		}

		private static Type LookupValueType(FieldInfo field)
		{
			return null;
		}

		private static JsonFieldInfo GetSerializationFieldInfoOrNull(FieldInfo field)
		{
			return null;
		}
	}
}
