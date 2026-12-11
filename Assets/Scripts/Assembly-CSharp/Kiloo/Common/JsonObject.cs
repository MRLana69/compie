using System;
using System.Collections;
using JetBrains.Annotations;

namespace Kiloo.Common
{
	public class JsonObject
	{
		[NotNull]
		private readonly IDictionary _json;

		// C# has no syntax for parameterized property 'Item'.
		public object get_Item([NotNull] string key)
		{
			return null;
		}

		public void set_Item([NotNull] string key, object value)
		{
		}

		public JsonObject([CanBeNull] object json = null)
		{
		}

		public static JsonObject Deserialize(string json)
		{
			return null;
		}

		public string Serialize()
		{
			return null;
		}

		public void Remove([NotNull] string key)
		{
		}

		[Pure]
		public T Get<T>([NotNull] string key, IFormatProvider provider = null)
		{
			return default;
		}

		[Pure]
		public T Get<T>([NotNull] string key, T defaultValue, IFormatProvider provider = null)
		{
			return default;
		}

		[Pure]
		public bool TryGet<T>([NotNull] string key, out T result, IFormatProvider provider = null)
		{
			result = default;
			return false;
		}

		[Pure]
		public static T Get<T>([CanBeNull] object jsonObject, [NotNull] string key, IFormatProvider provider = null)
		{
			return default;
		}

		[Pure]
		public static T Get<T>([CanBeNull] object jsonObject, [NotNull] string key, T defaultValue, IFormatProvider provider = null)
		{
			return default;
		}

		[Pure]
		public static bool TryGet<T>([CanBeNull] object jsonObject, [NotNull] string key, out T result, [CanBeNull] IFormatProvider provider = null)
		{
			result = default;
			return false;
		}

		[Pure]
		public static T ConvertValue<T>([CanBeNull] object json, IFormatProvider provider = null)
		{
			return default;
		}

		[Pure]
		public static bool HasKey([CanBeNull] object jsonObject, [NotNull] string key)
		{
			return false;
		}

		[Pure]
		public bool HasKey([NotNull] string key)
		{
			return false;
		}

		[Pure]
		public bool CanSerialize()
		{
			return false;
		}

		[Pure]
		public static bool CanSerialize([CanBeNull] object value)
		{
			return false;
		}
	}
}
