using System.Collections;
using System.IO;
using System.Net.Cache;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Threading.Tasks;

namespace System.Net;

[Serializable]
public abstract class WebRequest : MarshalByRefObject, ISerializable
{
	internal class DesignerWebRequestCreate : IWebRequestCreate
	{
		public WebRequest Create(Uri uri)
		{
			return null;
		}
	}

	internal class WebProxyWrapperOpaque : IWebProxy
	{
		protected readonly WebProxy webProxy;

		public ICredentials Credentials => null;

		public Uri GetProxy(Uri destination)
		{
			return null;
		}

		public bool IsBypassed(Uri host)
		{
			return false;
		}
	}

	internal class WebProxyWrapper : WebProxyWrapperOpaque
	{
		internal WebProxy WebProxy => null;
	}

	private static ArrayList s_PrefixList;

	private static object s_InternalSyncObject;

	private static TimerThread.Queue s_DefaultTimerQueue;

	private AuthenticationLevel m_AuthenticationLevel;

	private TokenImpersonationLevel m_ImpersonationLevel;

	private RequestCachePolicy m_CachePolicy;

	private RequestCacheProtocol m_CacheProtocol;

	private RequestCacheBinding m_CacheBinding;

	private static DesignerWebRequestCreate webRequestCreate;

	private static IWebProxy s_DefaultWebProxy;

	private static bool s_DefaultWebProxyInitialized;

	private static object InternalSyncObject => null;

	internal static ArrayList PrefixList => null;

	public virtual RequestCachePolicy CachePolicy
	{
		set
		{
		}
	}

	public virtual string Method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual Uri RequestUri => null;

	public virtual string ConnectionGroupName
	{
		set
		{
		}
	}

	public virtual WebHeaderCollection Headers => null;

	public virtual long ContentLength
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public virtual ICredentials Credentials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool UseDefaultCredentials
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual IWebProxy Proxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool PreAuthenticate
	{
		set
		{
		}
	}

	public virtual int Timeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal RequestCacheProtocol CacheProtocol
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal static IWebProxy InternalDefaultWebProxy => null;

	public static IWebProxy DefaultWebProxy => null;

	private static WebRequest Create(Uri requestUri, bool useUriBase)
	{
		return null;
	}

	public static WebRequest Create(string requestUriString)
	{
		return null;
	}

	public static WebRequest Create(Uri requestUri)
	{
		return null;
	}

	private static ArrayList PopulatePrefixList()
	{
		return null;
	}

	protected WebRequest()
	{
	}

	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void InternalSetCachePolicy(RequestCachePolicy policy)
	{
	}

	public virtual WebResponse GetResponse()
	{
		return null;
	}

	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return null;
	}

	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return null;
	}

	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return null;
	}

	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult)
	{
		return null;
	}

	public virtual Task<Stream> GetRequestStreamAsync()
	{
		return null;
	}

	public virtual Task<WebResponse> GetResponseAsync()
	{
		return null;
	}

	private WindowsIdentity SafeCaptureIdenity()
	{
		return null;
	}

	public virtual void Abort()
	{
	}
}
