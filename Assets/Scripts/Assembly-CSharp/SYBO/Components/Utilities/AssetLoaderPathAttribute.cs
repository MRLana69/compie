using System;

namespace SYBO.Components.Utilities
{
	public class AssetLoaderPathAttribute : Attribute
	{
		public const string ErrorDirectoryDoesNotExist = "The specified path is deemed invalid. Please ensure that the direcotry exists. Specified path: {0}";

		public const string ErrorDirectoryResources = "The specified directory path does not end with '.../Resources'. Specified path: {0}";

		public const string ErrorDirectoryAssets = "The specified directory path does not start with 'Assets/'. Specified path: {0}";

		public const string FileExtension = ".asset";

		private string _directory;

		private string _assetName;

		public string Directory => null;

		public string AssetName => null;

		public string AssetNameWithFileExtension => null;

		public string FullPath => null;

		public AssetLoaderPathAttribute(string directoryPath, string assetName)
		{
		}

		private bool ValidateDirectoryPath(string directoryPath)
		{
			return false;
		}

		private string GetFullSystemPathTo(string assetFolderRelativePath)
		{
			return null;
		}
	}
}
