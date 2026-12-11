using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public class SafeFileSystem : IFileSystem, IDirectory, IFileSystemEntry
	{
		private abstract class FileSystemEntry : IFileSystemEntry
		{
			public readonly SafeFileSystem fileSystem;

			public readonly string absolutePath;

			public string name { get; private set; }

			public abstract bool exists { get; }

			protected FileSystemEntry([NotNull] SafeFileSystem fileSystem, [NotNull] string absolutePath)
			{
			}

			public string GetPath(IDirectory relativeTo)
			{
				return null;
			}

			public IDirectory GetParent()
			{
				return null;
			}
		}

		private class FileSystemFile : FileSystemEntry, IFile, IFileSystemEntry
		{
			public override bool exists => false;

			public FileSystemFile(SafeFileSystem fileSystem, string absolutePath) : base(fileSystem, absolutePath)
			{
			}

			public long GetSize()
			{
				return 0L;
			}

			public void Delete()
			{
			}

			public void CopyTo(IFile destination, bool overwrite)
			{
			}

			public void MoveTo(IFile destination)
			{
			}

			public Stream OpenRead()
			{
				return null;
			}

			public Stream OpenWrite(bool replaceExisting)
			{
				return null;
			}

			public void Save(WriteDataFunc writeDataFunc)
			{
			}

			[Pure]
			public object Load(ReadDataFunc readDataFunc)
			{
				return null;
			}

			public bool Revert()
			{
				return false;
			}

			private bool Revert(string fullPath)
			{
				return false;
			}

			private void Backup(string fullPath, int level)
			{
			}

			[Pure]
			private object InternalLoad(ReadDataFunc readDataFunc, string fullPath)
			{
				return null;
			}

			private void EnsureParentDirectoryExists(string fullPath)
			{
			}
		}

		private class FileSystemDirectory : FileSystemEntry, IDirectory, IFileSystemEntry
		{
			public override bool exists => false;

			public FileSystemDirectory(SafeFileSystem fileSystem, string absolutePath) : base(fileSystem, absolutePath)
			{
			}

			public IEnumerable<IDirectory> GetSubdirectories()
			{
				return null;
			}

			public IEnumerable<IFile> GetFiles()
			{
				return null;
			}

			public IFile File(string path)
			{
				return null;
			}

			public IDirectory Subdirectory(string path)
			{
				return null;
			}

			public string ToRelativePath(string path)
			{
				return null;
			}

			public void Delete(bool recursive)
			{
			}
		}

		public readonly string absolutePath;

		public readonly int backups;

		private const string TEMP_SUFFIX = ".temp";

		private const string BAK_SUFFIX = ".bak";

		private readonly byte[] _salt;

		public string name { get; private set; }

		public bool exists => false;

		public SafeFileSystem(string path, byte[] salt = null, int backups = 0)
		{
		}

		[Pure]
		public SafeFileSystem WithPath([NotNull] string newPath)
		{
			return null;
		}

		[Pure]
		public SafeFileSystem WithSalt([CanBeNull] byte[] newSalt)
		{
			return null;
		}

		[Pure]
		public SafeFileSystem WithBackups(int newBackups)
		{
			return null;
		}

		[Pure]
		public string GetAbsolutePath(IFileSystemEntry entry)
		{
			return null;
		}

		public string GetPath(IDirectory relativeTo)
		{
			return null;
		}

		public IDirectory GetParent()
		{
			return null;
		}

		public IEnumerable<IDirectory> GetSubdirectories()
		{
			return null;
		}

		public IEnumerable<IFile> GetFiles()
		{
			return null;
		}

		public IFile File(string path)
		{
			return null;
		}

		public IDirectory Subdirectory(string path)
		{
			return null;
		}

		public string ToRelativePath(string path)
		{
			return null;
		}

		public void Delete(bool recursive = false)
		{
		}

		private static string AbsolutePath([NotNull] string root, [NotNull] string path)
		{
			return null;
		}

		private static string VirtualPath([NotNull] string root, [NotNull] string absolutePath)
		{
			return null;
		}

		private IEnumerable<IDirectory> GetDirectories([NotNull] string fullPath)
		{
			return null;
		}

		private IEnumerable<IFile> GetFiles([NotNull] string fullPath)
		{
			return null;
		}
	}
}
