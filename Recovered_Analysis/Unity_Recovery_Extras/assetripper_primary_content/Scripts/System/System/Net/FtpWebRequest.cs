using System.IO;
using System.Net.Sockets;
using System.Text;

namespace System.Net;

public sealed class FtpWebRequest : WebRequest
{
	private enum RequestState
	{
		Before = 0,
		Scheduled = 1,
		Connecting = 2,
		Authenticating = 3,
		OpeningData = 4,
		TransferInProgress = 5,
		Finished = 6,
		Aborted = 7,
		Error = 8
	}

	private Uri requestUri;

	private string file_name;

	private ServicePoint servicePoint;

	private Stream origDataStream;

	private Stream dataStream;

	private Stream controlStream;

	private StreamReader controlReader;

	private NetworkCredential credentials;

	private IPHostEntry hostEntry;

	private IPEndPoint localEndPoint;

	private IPEndPoint remoteEndPoint;

	private IWebProxy proxy;

	private int timeout;

	private int rwTimeout;

	private long offset;

	private bool binary;

	private bool enableSsl;

	private bool usePassive;

	private bool keepAlive;

	private string method;

	private string renameTo;

	private object locker;

	private RequestState requestState;

	private FtpAsyncResult asyncResult;

	private FtpWebResponse ftpResponse;

	private Stream requestStream;

	private string initial_path;

	private static readonly string[] supportedCommands;

	private Encoding dataEncoding;

	[System.MonoTODO]
	public override string ConnectionGroupName
	{
		set
		{
		}
	}

	public override long ContentLength
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public override ICredentials Credentials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool EnableSsl => false;

	[System.MonoTODO]
	public override WebHeaderCollection Headers => null;

	public override string Method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool PreAuthenticate
	{
		set
		{
		}
	}

	public override IWebProxy Proxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int ReadWriteTimeout => 0;

	public override Uri RequestUri => null;

	public ServicePoint ServicePoint => null;

	[System.MonoTODO]
	public override bool UseDefaultCredentials
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override int Timeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private string DataType => null;

	private RequestState State
	{
		get
		{
			return RequestState.Before;
		}
		set
		{
		}
	}

	internal FtpWebRequest(Uri uri)
	{
	}

	private static Exception GetMustImplement()
	{
		return null;
	}

	public override void Abort()
	{
	}

	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return null;
	}

	public override WebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return null;
	}

	public override WebResponse GetResponse()
	{
		return null;
	}

	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return null;
	}

	public override Stream EndGetRequestStream(IAsyncResult asyncResult)
	{
		return null;
	}

	private ServicePoint GetServicePoint()
	{
		return null;
	}

	private void ResolveHost()
	{
	}

	private void ProcessRequest()
	{
	}

	private void SetType()
	{
	}

	private string GetRemoteFolderPath(Uri uri)
	{
		return null;
	}

	private void CWDAndSetFileName(Uri uri)
	{
	}

	private void ProcessMethod()
	{
	}

	private void CloseControlConnection()
	{
	}

	internal void CloseDataConnection()
	{
	}

	private void CloseConnection()
	{
	}

	private void ProcessSimpleMethod()
	{
	}

	private void UploadData()
	{
	}

	private void DownloadData()
	{
	}

	private void CheckRequestStarted()
	{
	}

	private void OpenControlConnection()
	{
	}

	private static string GetInitialPath(FtpStatus status)
	{
		return null;
	}

	private Socket SetupPassiveConnection(string statusDescription, bool ipv6)
	{
		return null;
	}

	private int GetPortV4(string responseString)
	{
		return 0;
	}

	private int GetPortV6(string responseString)
	{
		return 0;
	}

	private string FormatAddress(IPAddress address, int Port)
	{
		return null;
	}

	private string FormatAddressV6(IPAddress address, int port)
	{
		return null;
	}

	private Exception CreateExceptionFromResponse(FtpStatus status)
	{
		return null;
	}

	internal void SetTransferCompleted()
	{
	}

	internal void OperationCompleted()
	{
	}

	private void SetCompleteWithError(Exception exc)
	{
	}

	private Socket InitDataConnection()
	{
		return null;
	}

	private void OpenDataConnection()
	{
	}

	private void Authenticate()
	{
	}

	private FtpStatus SendCommand(string command, params string[] parameters)
	{
		return null;
	}

	private FtpStatus SendCommand(bool waitResponse, string command, params string[] parameters)
	{
		return null;
	}

	internal static FtpStatus ServiceNotAvailable()
	{
		return null;
	}

	internal FtpStatus GetResponseStatus()
	{
		return null;
	}

	private void InitiateSecureConnection(ref Stream stream)
	{
	}

	internal bool ChangeToSSLSocket(ref Stream stream)
	{
		return false;
	}

	private bool InFinalState()
	{
		return false;
	}

	private bool InProgress()
	{
		return false;
	}

	internal void CheckIfAborted()
	{
	}

	private void CheckFinalState()
	{
	}
}
