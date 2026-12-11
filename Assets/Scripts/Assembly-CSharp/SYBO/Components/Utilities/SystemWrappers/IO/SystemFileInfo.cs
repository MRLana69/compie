using System.IO;
using SYBO.Components.Base.WrappedSystem.IO;

namespace SYBO.Components.Utilities.SystemWrappers.IO
{
	public class SystemFileInfo : SystemFileSystemInfo, IFileInfo, IFileSystemInfo
	{
		private FileInfo _wrappedInfo;

		long IFileInfo.Length => 0L;

		string IFileInfo.DirectoryName => null;

		bool IFileInfo.IsReadOnly
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		IDirectoryInfo IFileInfo.Directory => null;

		private SystemFileInfo(FileInfo wrapped)
			: base(null)
		{
		}

		StreamWriter IFileInfo.AppendText()
		{
			return null;
		}

		IFileInfo IFileInfo.CopyTo(string destFileName, bool overwrite)
		{
			return null;
		}

		IFileInfo IFileInfo.CopyTo(string destFileName)
		{
			return null;
		}

		Stream IFileInfo.Create()
		{
			return null;
		}

		StreamWriter IFileInfo.CreateText()
		{
			return null;
		}

		void IFileInfo.Decrypt()
		{
		}

		void IFileInfo.Encrypt()
		{
		}

		void IFileInfo.MoveTo(string destFileName)
		{
		}

		Stream IFileInfo.Open(FileMode mode, FileAccess access, FileShare share)
		{
			return null;
		}

		Stream IFileInfo.Open(FileMode mode, FileAccess access)
		{
			return null;
		}

		Stream IFileInfo.Open(FileMode mode)
		{
			return null;
		}

		Stream IFileInfo.OpenRead()
		{
			return null;
		}

		StreamReader IFileInfo.OpenText()
		{
			return null;
		}

		Stream IFileInfo.OpenWrite()
		{
			return null;
		}

		IFileInfo IFileInfo.Replace(string destinationFileName, string destinationBackupFileName)
		{
			return null;
		}

		IFileInfo IFileInfo.Replace(string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
		{
			return null;
		}

		public static IFileInfo Wrap(FileInfo info)
		{
			return null;
		}

		public static IFileInfo[] Wrap(FileInfo[] infos)
		{
			return null;
		}
	}
}
