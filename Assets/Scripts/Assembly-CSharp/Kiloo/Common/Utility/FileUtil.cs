using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class FileUtil
	{
		public static void CopyFileOrDirectory(string from, string to, bool copySubDirs = true)
		{
		}

		public static void CopyDirectory(string sourceDirName, string destDirName, bool copySubDirs)
		{
		}

		public static void WriteAllBytes(string filename, byte[] bytes)
		{
		}

		[NotNull]
		public static byte[] ReadAllBytes(string filename)
		{
			return null;
		}

		public static void SetLastWriteTimeUtc([NotNull] this FileInfo fileInfo, DateTime time)
		{
		}

		public static DateTime GetLastWriteTimeUtc([NotNull] this FileInfo fileInfo)
		{
			return default;
		}

		public static bool ArraysAreEqual<T>(T[] a, T[] b)
		{
			return false;
		}

		[NotNull]
		public static Dictionary<E, int> ReadEnumIntDictionary<E>(BinaryReader reader)
		{
			return null;
		}

		public static void WriteEnumIntDictionary<E>(BinaryWriter writer, IDictionary<E, int> dict)
		{
		}

		[NotNull]
		public static Dictionary<E, string> ReadEnumStringDictionary<E>(BinaryReader reader)
		{
			return null;
		}

		public static void WriteEnumStringDictionary<E>(BinaryWriter writer, IDictionary<E, string> dict)
		{
		}

		[NotNull]
		public static Dictionary<string, string> ReadStringStringDictionary(BinaryReader reader)
		{
			return null;
		}

		public static void WriteStringStringDictionary(BinaryWriter writer, IDictionary<string, string> dict)
		{
		}

		private static int GetSlotForPath(string path)
		{
			return 0;
		}

		public static FileInfo[] GetFilesForPath(string path, bool slotsOnly = false)
		{
			return null;
		}

		private static int GetMostRecentSlot(string path, bool fixTimestamps)
		{
			return 0;
		}

		private static byte[] TryLoadFile(string path, byte[] secretBytes = null)
		{
			return null;
		}

		public static byte[] Load([NotNull] string path, string secret = null, string alternatePath = null, bool useLastModifiedPathIfNoSlots = false)
		{
			return null;
		}

		public static void Save([NotNull] string path, [NotNull] byte[] data, string secret = null, int offset = 0, int length = -1, int redundancy = 0, int slots = 0, string alternatePath = null, int alternateRedundancy = 0, int alternateSlots = 0)
		{
		}

		public static void SafeSave([NotNull] string path, [NotNull] byte[] data, string secret = null, int offset = 0, int length = -1)
		{
		}

		public static void DebugCorruptFile(string path)
		{
		}

		public static void LogError(string msg)
		{
		}

		public static void LogWarning(string msg)
		{
		}

		public static void Log(string msg)
		{
		}
	}
}
