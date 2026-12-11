using System;
using System.Collections.Generic;
using System.IO;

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

		public static List<FileInfo> GetAllFilesInDirectoryRecursive(string path)
		{
			return null;
		}

		private static void ProcessDirectory(string path, ref List<FileInfo> fileInfos)
		{
		}

		private static void ProcessFile(FileInfo path, ref List<FileInfo> fileInfos)
		{
		}

		public static Type[] GetAllDerivedTypes(this AppDomain aAppDomain, Type aType)
		{
			return null;
		}

		public static void DirectoryCopySafe(string sourceDirName, string destDirName, bool copySubDirs)
		{
		}

		public static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
		{
		}
	}
}
