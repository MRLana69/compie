using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class JsonSerializerExtensions
	{
		public static string ToJson([NotNull] this IJsonSerializer serializer, [CanBeNull] object value)
		{
			return null;
		}

		[Pure]
		public static object FromJson([NotNull] this IJsonSerializer serializer, [NotNull] Type type, [NotNull] string json)
		{
			return null;
		}

		[Pure]
		public static T FromJson<T>([NotNull] this IJsonSerializer serializer, [NotNull] string json)
		{
			return default;
		}

		[Pure]
		public static T ReadJsonValue<T>([NotNull] this IJsonSerializer serializer, [NotNull] TextReader reader)
		{
			return default;
		}

		[Pure]
		public static T ConvertValue<T>([NotNull] this IJsonSerializer serializer, [CanBeNull] object value)
		{
			return default;
		}

		public static void WriteJsonValue([NotNull] this TextWriter writer, [CanBeNull] object value, [NotNull] IJsonSerializer serializer)
		{
		}

		public static T ReadJsonValue<T>([NotNull] this TextReader reader, [NotNull] IJsonSerializer serializer)
		{
			return default;
		}

		public static object ReadJsonValue([NotNull] this TextReader reader, [NotNull] Type type, [NotNull] IJsonSerializer serializer)
		{
			return null;
		}
	}
}
