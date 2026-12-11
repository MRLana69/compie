using System;
using System.IO;
using System.Text;

namespace SYBO.Components.Base.WrappedSystem.IO
{
	public interface IFile
	{
		IFileInfo GetInfo(string fileName);

		void AppendAllText(string path, string contents);

		void AppendAllText(string path, string contents, Encoding encoding);

		StreamWriter AppendText(string path);

		void Copy(string sourceFileName, string destFileName);

		void Copy(string sourceFileName, string destFileName, bool overwrite);

		Stream Create(string path);

		Stream Create(string path, int bufferSize);

		StreamWriter CreateText(string path);

		void Decrypt(string path);

		void Delete(string path);

		void Encrypt(string path);

		bool Exists(string path);

		DateTime GetCreationTime(string path);

		DateTime GetCreationTimeUtc(string path);

		DateTime GetLastAccessTime(string path);

		DateTime GetLastAccessTimeUtc(string path);

		DateTime GetLastWriteTime(string path);

		DateTime GetLastWriteTimeUtc(string path);

		void Move(string sourceFileName, string destFileName);

		Stream Open(string path, FileMode mode);

		Stream Open(string path, FileMode mode, FileAccess access);

		Stream Open(string path, FileMode mode, FileAccess access, FileShare share);

		Stream OpenRead(string path);

		StreamReader OpenText(string path);

		Stream OpenWrite(string path);

		byte[] ReadAllBytes(string path);

		string[] ReadAllLines(string path);

		string[] ReadAllLines(string path, Encoding encoding);

		string ReadAllText(string path, Encoding encoding);

		string ReadAllText(string path);

		void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName);

		void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors);

		void SetCreationTime(string path, DateTime creationTime);

		void SetCreationTimeUtc(string path, DateTime creationTimeUtc);

		void SetLastAccessTime(string path, DateTime lastAccessTime);

		void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc);

		void SetLastWriteTime(string path, DateTime lastWriteTime);

		void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc);

		void WriteAllBytes(string path, byte[] bytes);

		void WriteAllLines(string path, string[] contents);

		void WriteAllLines(string path, string[] contents, Encoding encoding);

		void WriteAllText(string path, string contents);

		void WriteAllText(string path, string contents, Encoding encoding);
	}
}
