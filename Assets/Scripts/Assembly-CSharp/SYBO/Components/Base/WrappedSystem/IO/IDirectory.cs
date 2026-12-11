using System;
using System.IO;

namespace SYBO.Components.Base.WrappedSystem.IO
{
	public interface IDirectory
	{
		IDirectoryInfo CreateDirectory(string path);

		void Delete(string path);

		void Delete(string path, bool recursive);

		bool Exists(string path);

		DateTime GetCreationTime(string path);

		DateTime GetCreationTimeUtc(string path);

		string GetCurrentDirectory();

		string[] GetDirectories(string path, string searchPattern, SearchOption searchOption);

		string[] GetDirectories(string path, string searchPattern);

		string[] GetDirectories(string path);

		string GetDirectoryRoot(string path);

		string[] GetFiles(string path);

		string[] GetFiles(string path, string searchPattern);

		string[] GetFiles(string path, string searchPattern, SearchOption searchOption);

		string[] GetFileSystemEntries(string path);

		string[] GetFileSystemEntries(string path, string searchPattern);

		DateTime GetLastAccessTime(string path);

		DateTime GetLastAccessTimeUtc(string path);

		DateTime GetLastWriteTime(string path);

		DateTime GetLastWriteTimeUtc(string path);

		string[] GetLogicalDrives();

		IDirectoryInfo GetParent(string path);

		void Move(string sourceDirName, string destDirName);

		void SetCreationTime(string path, DateTime creationTime);

		void SetCreationTimeUtc(string path, DateTime creationTimeUtc);

		void SetCurrentDirectory(string path);

		void SetLastAccessTime(string path, DateTime lastAccessTime);

		void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc);

		void SetLastWriteTime(string path, DateTime lastWriteTime);

		void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc);
	}
}
