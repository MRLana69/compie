using System.IO;

namespace SYBO.Components.Base.WrappedSystem.IO
{
	public interface IDirectoryInfo : IFileSystemInfo
	{
		IDirectoryInfo Parent { get; }

		IDirectoryInfo Root { get; }

		void Create();

		IDirectoryInfo CreateSubdirectory(string path);

		void MoveTo(string destDirName);

		void Delete(bool recursive);

		IDirectoryInfo[] GetDirectories();

		IDirectoryInfo[] GetDirectories(string searchPattern);

		IDirectoryInfo[] GetDirectories(string searchPattern, SearchOption searchOption);

		IFileInfo[] GetFiles();

		IFileInfo[] GetFiles(string searchPattern, SearchOption searchOption);

		IFileInfo[] GetFiles(string searchPattern);

		IFileSystemInfo[] GetFileSystemInfos();

		IFileSystemInfo[] GetFileSystemInfos(string searchPattern);
	}
}
