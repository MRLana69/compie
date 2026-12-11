using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class SerializerExtensions
	{
		public static byte[] Serialize([NotNull] this ISerializer serializer, [NotNull] object value)
		{
			return null;
		}

		[Pure]
		public static T ReadObject<T>([NotNull] this ISerializer serializer, [NotNull] Stream inputStream, bool allowBuffering)
		{
			return default;
		}

		[Pure]
		public static T Deserialize<T>([NotNull] this ISerializer serializer, [NotNull] byte[] data)
		{
			return default;
		}

		[Pure]
		public static T ConvertValue<T>([NotNull] this ISerializer serializer, [CanBeNull] object value)
		{
			return default;
		}

		public static void WriteObject([NotNull] this Stream outputStream, [NotNull] object value, [NotNull] ISerializer serializer)
		{
		}

		public static object ReadObject([NotNull] this Stream inputStream, [NotNull] Type type, [NotNull] ISerializer serializer, bool allowBuffering)
		{
			return null;
		}

		public static T ReadObject<T>([NotNull] this Stream inputStream, [NotNull] ISerializer serializer, bool allowBuffering)
		{
			return default;
		}
	}
}
