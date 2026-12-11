using System.IO;
using System.Runtime.Serialization;
using System.Threading;

namespace System.Net;

[Serializable]
public class FileWebRequest : WebRequest, ISerializable
{
	private static WaitCallback s_GetRequestStreamCallback;

	private static WaitCallback s_GetResponseCallback;

	private string m_connectionGroupName;

	private long m_contentLength;

	private ICredentials m_credentials;

	private FileAccess m_fileAccess;

	private WebHeaderCollection m_headers;

	private string m_method;

	private bool m_preauthenticate;

	private IWebProxy m_proxy;

	private ManualResetEvent m_readerEvent;

	private bool m_readPending;

	private WebResponse m_response;

	private Stream m_stream;

	private bool m_syncHint;

	private int m_timeout;

	private Uri m_uri;

	private bool m_writePending;

	private bool m_writing;

	private LazyAsyncResult m_WriteAResult;

	private LazyAsyncResult m_ReadAResult;

	private int m_Aborted;

	internal bool Aborted => false;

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

	public override Uri RequestUri => null;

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

	internal FileWebRequest(Uri uri)
	{
	}

	[Obsolete]
	protected FileWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return null;
	}

	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return null;
	}

	private bool CanGetRequestStream()
	{
		return false;
	}

	public override Stream EndGetRequestStream(IAsyncResult asyncResult)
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

	private static void GetRequestStreamCallback(object state)
	{
	}

	private static void GetResponseCallback(object state)
	{
	}

	internal void UnblockReader()
	{
	}

	public override void Abort()
	{
	}
}
