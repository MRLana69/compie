using System;

namespace SYBO.Components.Base.WrappedSystem.IO
{
	public interface IFileSystemInfo
	{
		DateTime LastAccessTimeUtc { get; set; }

		DateTime LastAccessTime { get; set; }

		DateTime CreationTimeUtc { get; set; }

		DateTime CreationTime { get; set; }

		DateTime LastWriteTime { get; set; }

		DateTime LastWriteTimeUtc { get; set; }

		string Extension { get; }

		string Name { get; }

		bool Exists { get; }

		string FullName { get; }

		void Delete();

		void Refresh();
	}
}
