using System;
using System.Collections;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Serialization.Parsing
{
	public static class BsonBinaryWriterExtensions
	{
		private static readonly DateTime _epoch;

		private static bool CanBeBsonObject(object obj)
		{
			return false;
		}

		public static void WriteBsonObject([NotNull] this BinaryWriter writer, [NotNull] object obj, KilooSerializerMapping mapping)
		{
		}

		private static void WriteBsonProperty([NotNull] this BinaryWriter writer, [NotNull] string name, [CanBeNull] object value, KilooSerializerMapping mapping)
		{
		}

		private static void WriteBsonArray(this BinaryWriter writer, IEnumerable array, KilooSerializerMapping mapping)
		{
		}

		private static void WriteBsonBinaryData(this BinaryWriter writer, byte subType, byte[] buf)
		{
		}

		private static void WriteBsonCString(this BinaryWriter writer, string value)
		{
		}

		private static void WriteBsonString(this BinaryWriter writer, string value)
		{
		}

		private static void WriteBsonDateTime(this BinaryWriter writer, DateTime value)
		{
		}
	}
}
