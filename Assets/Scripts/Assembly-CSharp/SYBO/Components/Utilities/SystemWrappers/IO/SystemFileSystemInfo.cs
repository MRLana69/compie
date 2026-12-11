using System;
using System.IO;
using SYBO.Components.Base.WrappedSystem.IO;

namespace SYBO.Components.Utilities.SystemWrappers.IO
{
	public class SystemFileSystemInfo : IFileSystemInfo
	{
		private FileSystemInfo _wrappedInfo;

		DateTime IFileSystemInfo.LastAccessTimeUtc
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		DateTime IFileSystemInfo.LastAccessTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		DateTime IFileSystemInfo.CreationTimeUtc
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		DateTime IFileSystemInfo.CreationTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		DateTime IFileSystemInfo.LastWriteTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		DateTime IFileSystemInfo.LastWriteTimeUtc
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		string IFileSystemInfo.Extension => null;

		string IFileSystemInfo.Name => null;

		bool IFileSystemInfo.Exists => false;

		string IFileSystemInfo.FullName => null;

		protected SystemFileSystemInfo(FileSystemInfo wrapped)
		{
		}

		void IFileSystemInfo.Delete()
		{
		}

		void IFileSystemInfo.Refresh()
		{
		}

		public static IFileSystemInfo Wrap(FileSystemInfo info)
		{
			return null;
		}

		public static IFileSystemInfo[] Wrap(FileSystemInfo[] infos)
		{
			return null;
		}
	}
}
