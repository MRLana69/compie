using System;
using System.Net.Sockets;
using System.Text;

namespace SYBO.Components.Logging.Ftp
{
	public class FtpClient
	{
		public class FtpException : Exception
		{
			public int ResultCode;

			public FtpException(string message, int resultCode = -1)
			{
			}

			public FtpException(string message, Exception innerException, int resultCode = -1)
			{
			}

			public static FtpException FromResult(string result)
			{
				return null;
			}
		}

		private static int BUFFER_SIZE;

		private static Encoding ASCII;

		private bool verboseDebugging;

		private string server;

		private string remotePath;

		private string username;

		private string password;

		private string message;

		private string result;

		private int port;

		private int bytes;

		private int resultCode;

		private bool loggedin;

		private bool binMode;

		private byte[] buffer;

		private Socket clientSocket;

		private int timeoutSeconds;

		public bool VerboseDebugging
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int Port
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Timeout
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public string Server
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int RemotePort
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public string RemotePath
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Username
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Password
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool BinaryMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public FtpClient()
		{
		}

		public FtpClient(string server, string username, string password)
		{
		}

		public FtpClient(string server, string username, string password, int timeoutSeconds, int port)
		{
		}

		public void Login()
		{
		}

		public void Close()
		{
		}

		public string[] GetFileList()
		{
			return null;
		}

		public string[] GetFileList(string mask)
		{
			return null;
		}

		public long GetFileSize(string fileName)
		{
			return 0L;
		}

		public void Download(string remFileName)
		{
		}

		public void Download(string remFileName, bool resume)
		{
		}

		public void Download(string remFileName, string locFileName)
		{
		}

		public void Download(string remFileName, string locFileName, bool resume)
		{
		}

		public void Upload(string fileName)
		{
		}

		public void Upload(string fileName, string destFilename)
		{
		}

		public void Upload(string fileName, bool resume)
		{
		}

		public void Upload(string fileName, bool resume, string destFilename)
		{
		}

		public void WriteFile(string remoteFileName, byte[] data)
		{
		}

		public void AppendFile(string remoteFileName, byte[] data)
		{
		}

		public void UploadDirectory(string path, bool recurse)
		{
		}

		public void UploadDirectory(string path, bool recurse, string mask)
		{
		}

		public void DeleteFile(string fileName)
		{
		}

		public void RenameFile(string oldFileName, string newFileName, bool overwrite)
		{
		}

		public void MakeDir(string dirName)
		{
		}

		public void RemoveDir(string dirName)
		{
		}

		public void ChangeDir(string dirName)
		{
		}

		private void readResponse()
		{
		}

		private string readLine()
		{
			return null;
		}

		private void sendCommand(string command)
		{
		}

		private Socket createDataSocket()
		{
			return null;
		}

		private void cleanup()
		{
		}

		~FtpClient()
		{
		}
	}
}
