using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class BsonSerializerExtensions
	{
		[Pure]
		public static byte[] ToBson([NotNull] this IBsonSerializer serializer, [NotNull] object value)
		{
			return null;
		}

		[Pure]
		public static object FromBson([NotNull] this IBsonSerializer serializer, [NotNull] Type type, [NotNull] byte[] data)
		{
			return null;
		}

		[Pure]
		public static T FromBson<T>([NotNull] this IBsonSerializer serializer, [NotNull] byte[] data)
		{
			return default;
		}

		[Pure]
		public static T ConvertValue<T>([NotNull] this IBsonSerializer serializer, [CanBeNull] object value)
		{
			return default;
		}

		public static T ReadBsonObject<T>([NotNull] this IBsonSerializer serializer, [NotNull] BinaryReader reader)
		{
			return default;
		}

		public static void WriteBsonObject([NotNull] this BinaryWriter writer, [NotNull] object value, [NotNull] IBsonSerializer serializer)
		{
		}

		public static object ReadBsonObject([NotNull] this BinaryReader reader, [NotNull] Type type, [NotNull] IBsonSerializer serializer)
		{
			return null;
		}

		public static T ReadBsonObject<T>([NotNull] this BinaryReader reader, [NotNull] IBsonSerializer serializer)
		{
			return default;
		}
	}
}
