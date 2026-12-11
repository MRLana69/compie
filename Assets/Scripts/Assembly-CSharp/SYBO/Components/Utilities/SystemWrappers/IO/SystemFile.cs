using System;
using System.IO;
using System.Text;
using SYBO.Components.Base.WrappedSystem.IO;

namespace SYBO.Components.Utilities.SystemWrappers.IO
{
	public class SystemFile : IFile
	{
		private static readonly IFile _instance;

		public static IFile GetWrapper()
		{
			return null;
		}

		IFileInfo IFile.GetInfo(string fileName)
		{
			return null;
		}

		void IFile.AppendAllText(string path, string contents)
		{
		}

		void IFile.AppendAllText(string path, string contents, Encoding encoding)
		{
		}

		StreamWriter IFile.AppendText(string path)
		{
			return null;
		}

		void IFile.Copy(string sourceFileName, string destFileName)
		{
		}

		void IFile.Copy(string sourceFileName, string destFileName, bool overwrite)
		{
		}

		Stream IFile.Create(string path)
		{
			return null;
		}

		Stream IFile.Create(string path, int bufferSize)
		{
			return null;
		}

		StreamWriter IFile.CreateText(string path)
		{
			return null;
		}

		void IFile.Decrypt(string path)
		{
		}

		void IFile.Delete(string path)
		{
		}

		void IFile.Encrypt(string path)
		{
		}

		bool IFile.Exists(string path)
		{
			return false;
		}

		DateTime IFile.GetCreationTime(string path)
		{
			return default;
		}

		DateTime IFile.GetCreationTimeUtc(string path)
		{
			return default;
		}

		DateTime IFile.GetLastAccessTime(string path)
		{
			return default;
		}

		DateTime IFile.GetLastAccessTimeUtc(string path)
		{
			return default;
		}

		DateTime IFile.GetLastWriteTime(string path)
		{
			return default;
		}

		DateTime IFile.GetLastWriteTimeUtc(string path)
		{
			return default;
		}

		void IFile.Move(string sourceFileName, string destFileName)
		{
		}

		Stream IFile.Open(string path, FileMode mode)
		{
			return null;
		}

		Stream IFile.Open(string path, FileMode mode, FileAccess access)
		{
			return null;
		}

		Stream IFile.Open(string path, FileMode mode, FileAccess access, FileShare share)
		{
			return null;
		}

		Stream IFile.OpenRead(string path)
		{
			return null;
		}

		StreamReader IFile.OpenText(string path)
		{
			return null;
		}

		Stream IFile.OpenWrite(string path)
		{
			return null;
		}

		byte[] IFile.ReadAllBytes(string path)
		{
			return null;
		}

		string[] IFile.ReadAllLines(string path)
		{
			return null;
		}

		string[] IFile.ReadAllLines(string path, Encoding encoding)
		{
			return null;
		}

		string IFile.ReadAllText(string path, Encoding encoding)
		{
			return null;
		}

		string IFile.ReadAllText(string path)
		{
			return null;
		}

		void IFile.Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName)
		{
		}

		void IFile.Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
		{
		}

		void IFile.SetCreationTime(string path, DateTime creationTime)
		{
		}

		void IFile.SetCreationTimeUtc(string path, DateTime creationTimeUtc)
		{
		}

		void IFile.SetLastAccessTime(string path, DateTime lastAccessTime)
		{
		}

		void IFile.SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
		{
		}

		void IFile.SetLastWriteTime(string path, DateTime lastWriteTime)
		{
		}

		void IFile.SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
		{
		}

		void IFile.WriteAllBytes(string path, byte[] bytes)
		{
		}

		void IFile.WriteAllLines(string path, string[] contents)
		{
		}

		void IFile.WriteAllLines(string path, string[] contents, Encoding encoding)
		{
		}

		void IFile.WriteAllText(string path, string contents)
		{
		}

		void IFile.WriteAllText(string path, string contents, Encoding encoding)
		{
		}
	}
}
