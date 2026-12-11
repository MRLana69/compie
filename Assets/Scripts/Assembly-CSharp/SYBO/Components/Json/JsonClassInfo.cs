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

		private FieldInfo _keyField;

		private FieldInfo _jsonContextField;

		[ThreadStatic]
		private static Dictionary<Type, JsonClassInfo> _cachedClassInfo;

		public bool TypeHasKey => false;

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

		private static bool ShouldSerializeField(FieldInfo field, out bool serializeAsKey, out bool isKeyField, out bool enumAsString, out string serializedName, out int sizeLimit, out bool failOnSizeLimit)
		{
			serializeAsKey = default;
			isKeyField = default;
			enumAsString = default;
			serializedName = null;
			sizeLimit = default;
			failOnSizeLimit = default;
			return false;
		}
	}
}
