using System;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class FileSystemExtensions
	{
		public static void WriteAllBytes([NotNull] this IFile file, [NotNull] byte[] bytes)
		{
		}

		[NotNull]
		public static byte[] ReadAllBytes([NotNull] this IFile file)
		{
			return null;
		}

		public static void SaveRawData([NotNull] this IFile file, [NotNull] byte[] data)
		{
		}

		public static void SaveRawData(this IFile file, byte[] data, int offset, int count)
		{
		}

		public static byte[] LoadRawData([NotNull] this IFile file)
		{
			return null;
		}

		public static void SaveObject([NotNull] this IFile file, [NotNull] object data, [NotNull] ISerializer serializer)
		{
		}

		public static object LoadObject([NotNull] this IFile file, [NotNull] Type type, [NotNull] ISerializer serializer)
		{
			return null;
		}

		public static T LoadObject<T>([NotNull] this IFile file, [NotNull] ISerializer serializer)
		{
			return default;
		}

		public static void SaveJsonValue([NotNull] this IFile file, [CanBeNull] object data, [NotNull] IJsonSerializer serializer)
		{
		}

		public static object LoadJsonValue([NotNull] this IFile file, [NotNull] Type type, [NotNull] IJsonSerializer serializer)
		{
			return null;
		}

		public static T LoadJsonValue<T>([NotNull] this IFile file, [NotNull] IJsonSerializer serializer)
		{
			return default;
		}

		public static void SaveBsonObject([NotNull] this IFile file, [NotNull] object data, [NotNull] IBsonSerializer serializer)
		{
		}

		public static object LoadBsonObject([NotNull] this IFile file, [NotNull] Type type, [NotNull] IBsonSerializer serializer)
		{
			return null;
		}

		public static T LoadBsonObject<T>([NotNull] this IFile file, [NotNull] IBsonSerializer serializer)
		{
			return default;
		}
	}
}
