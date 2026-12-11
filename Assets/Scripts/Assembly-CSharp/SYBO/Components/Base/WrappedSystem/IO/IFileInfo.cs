using System.IO;

namespace SYBO.Components.Base.WrappedSystem.IO
{
	public interface IFileInfo : IFileSystemInfo
	{
		long Length { get; }

		string DirectoryName { get; }

		bool IsReadOnly { get; set; }

		IDirectoryInfo Directory { get; }

		StreamWriter AppendText();

		IFileInfo CopyTo(string destFileName, bool overwrite);

		IFileInfo CopyTo(string destFileName);

		Stream Create();

		StreamWriter CreateText();

		void Decrypt();

		void Encrypt();

		void MoveTo(string destFileName);

		Stream Open(FileMode mode, FileAccess access, FileShare share);

		Stream Open(FileMode mode, FileAccess access);

		Stream Open(FileMode mode);

		Stream OpenRead();

		StreamReader OpenText();

		Stream OpenWrite();

		IFileInfo Replace(string destinationFileName, string destinationBackupFileName);

		IFileInfo Replace(string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors);
	}
}
