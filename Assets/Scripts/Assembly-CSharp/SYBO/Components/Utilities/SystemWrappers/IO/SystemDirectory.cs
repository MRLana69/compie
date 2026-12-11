using System;
using System.IO;
using SYBO.Components.Base.WrappedSystem.IO;

namespace SYBO.Components.Utilities.SystemWrappers.IO
{
	public class SystemDirectory : IDirectory
	{
		private static readonly IDirectory _instance;

		public static IDirectory GetWrapper()
		{
			return null;
		}

		IDirectoryInfo IDirectory.CreateDirectory(string path)
		{
			return null;
		}

		void IDirectory.Delete(string path)
		{
		}

		void IDirectory.Delete(string path, bool recursive)
		{
		}

		bool IDirectory.Exists(string path)
		{
			return false;
		}

		DateTime IDirectory.GetCreationTime(string path)
		{
			return default;
		}

		DateTime IDirectory.GetCreationTimeUtc(string path)
		{
			return default;
		}

		string IDirectory.GetCurrentDirectory()
		{
			return null;
		}

		string[] IDirectory.GetDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		string[] IDirectory.GetDirectories(string path, string searchPattern)
		{
			return null;
		}

		string[] IDirectory.GetDirectories(string path)
		{
			return null;
		}

		string IDirectory.GetDirectoryRoot(string path)
		{
			return null;
		}

		string[] IDirectory.GetFiles(string path)
		{
			return null;
		}

		string[] IDirectory.GetFiles(string path, string searchPattern)
		{
			return null;
		}

		string[] IDirectory.GetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		string[] IDirectory.GetFileSystemEntries(string path)
		{
			return null;
		}

		string[] IDirectory.GetFileSystemEntries(string path, string searchPattern)
		{
			return null;
		}

		DateTime IDirectory.GetLastAccessTime(string path)
		{
			return default;
		}

		DateTime IDirectory.GetLastAccessTimeUtc(string path)
		{
			return default;
		}

		DateTime IDirectory.GetLastWriteTime(string path)
		{
			return default;
		}

		DateTime IDirectory.GetLastWriteTimeUtc(string path)
		{
			return default;
		}

		string[] IDirectory.GetLogicalDrives()
		{
			return null;
		}

		IDirectoryInfo IDirectory.GetParent(string path)
		{
			return null;
		}

		void IDirectory.Move(string sourceDirName, string destDirName)
		{
		}

		void IDirectory.SetCreationTime(string path, DateTime creationTime)
		{
		}

		void IDirectory.SetCreationTimeUtc(string path, DateTime creationTimeUtc)
		{
		}

		void IDirectory.SetCurrentDirectory(string path)
		{
		}

		void IDirectory.SetLastAccessTime(string path, DateTime lastAccessTime)
		{
		}

		void IDirectory.SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
		{
		}

		void IDirectory.SetLastWriteTime(string path, DateTime lastWriteTime)
		{
		}

		void IDirectory.SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
		{
		}
	}
}
