using System.Collections.Generic;
using System.IO;

public static class BetterStreamingAssets
{
	internal struct ReadInfo
	{
		public string readPath;

		public long size;

		public long offset;

		public uint crc32;
	}

	internal static class ApkImpl
	{
		private struct PartInfo
		{
			public long size;

			public long offset;

			public uint crc32;
		}

		private static string[] s_paths;

		private static PartInfo[] s_streamingAssets;

		public static string s_root;

		public static void Initialize(string dataPath, string streamingAssetsPath)
		{
		}

		public static bool TryGetInfo(string path, out ReadInfo info)
		{
			info = default;
			return false;
		}

		public static Stream OpenRead(string path)
		{
			return null;
		}

		private static void GetStreamingAssetsInfoFromJar(string apkPath, List<string> paths, List<PartInfo> parts)
		{
		}
	}

	public static void Initialize()
	{
	}

	public static bool FileExists(string path)
	{
		return false;
	}

	public static Stream OpenRead(string path)
	{
		return null;
	}

	public static StreamReader OpenText(string path)
	{
		return null;
	}

	public static string ReadAllText(string path)
	{
		return null;
	}

	private static void ThrowFileNotFound(string path)
	{
	}
}
