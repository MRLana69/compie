using System.IO;
using SYBO.Components.Base.WrappedSystem.IO;

namespace SYBO.Components.Utilities.SystemWrappers.IO
{
	public class SystemDirectoryInfo : SystemFileSystemInfo, IDirectoryInfo, IFileSystemInfo
	{
		private DirectoryInfo _wrappedInfo;

		IDirectoryInfo IDirectoryInfo.Parent => null;

		IDirectoryInfo IDirectoryInfo.Root => null;

		private SystemDirectoryInfo(DirectoryInfo wrapped)
			: base(null)
		{
		}

		void IDirectoryInfo.Create()
		{
		}

		IDirectoryInfo IDirectoryInfo.CreateSubdirectory(string path)
		{
			return null;
		}

		void IDirectoryInfo.Delete(bool recursive)
		{
		}

		void IFileSystemInfo.Delete()
		{
		}

		IDirectoryInfo[] IDirectoryInfo.GetDirectories()
		{
			return null;
		}

		IDirectoryInfo[] IDirectoryInfo.GetDirectories(string searchPattern)
		{
			return null;
		}

		IDirectoryInfo[] IDirectoryInfo.GetDirectories(string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		IFileInfo[] IDirectoryInfo.GetFiles()
		{
			return null;
		}

		IFileInfo[] IDirectoryInfo.GetFiles(string searchPattern)
		{
			return null;
		}

		IFileInfo[] IDirectoryInfo.GetFiles(string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		IFileSystemInfo[] IDirectoryInfo.GetFileSystemInfos()
		{
			return null;
		}

		IFileSystemInfo[] IDirectoryInfo.GetFileSystemInfos(string searchPattern)
		{
			return null;
		}

		void IDirectoryInfo.MoveTo(string destDirName)
		{
		}

		void IFileSystemInfo.Refresh()
		{
		}

		public static IDirectoryInfo Wrap(DirectoryInfo dir)
		{
			return null;
		}

		public static IDirectoryInfo[] Wrap(DirectoryInfo[] dirs)
		{
			return null;
		}
	}
}
