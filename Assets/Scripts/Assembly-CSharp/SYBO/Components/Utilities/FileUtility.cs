using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public static class FileUtility
	{
		public const string LocalPathPrefix = "file://";

		public static string ConvertToPathWithBackSlashes(string path)
		{
			return null;
		}

		public static string ConvertToPathWithForwardSlashes(string path)
		{
			return null;
		}

		public static bool IsLocalPath(string path)
		{
			return false;
		}

		public static string ConvertSlashesToSystemSeperatorChar(string path)
		{
			return null;
		}

		public static string CombinePaths(string pathA, string pathB, bool fixSlashesToMatchSystem = true)
		{
			return null;
		}

		public static string ConvertAbsolutePathToAssetFolderRelativePath(string absolutePath, bool fixSlashesToMatchSystem = true)
		{
			return null;
		}

		public static string ConvertAssetFolderRelativePathToAbsolutePath(string assetFolderRelativePath, bool fixSlashesToMatchSystem = true)
		{
			return null;
		}

		public static IEnumerable<string> GetFiles(string directoryPath, string fileSearchPattern)
		{
			return null;
		}

		public static void MoveDirectory(string path, string newPath)
		{
		}
	}
}
