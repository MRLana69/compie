using System.IO;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Mono.Security.Interface;

namespace System.Net;

[Serializable]
public class HttpWebRequest : WebRequest, ISerializable
{
	private enum NtlmAuthState
	{
		None = 0,
		Challenge = 1,
		Response = 2
	}

	private struct AuthorizationState
	{
		private readonly HttpWebRequest request = null;

		private readonly bool isProxy = false;

		private bool isCompleted = false;

		private NtlmAuthState ntlm_auth_state = NtlmAuthState.None;

		public bool IsCompleted => false;

		public NtlmAuthState NtlmAuthState => NtlmAuthState.None;

		public bool IsNtlmAuthenticated => false;

		public AuthorizationState(HttpWebRequest request, bool isProxy)
		{
		}

		public bool CheckAuthorization(WebResponse response, HttpStatusCode code)
		{
			return false;
		}

		public void Reset()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	private Uri requestUri;

	private Uri actualUri;

	private bool hostChanged;

	private bool allowAutoRedirect;

	private bool allowBuffering;

	private X509CertificateCollection certificates;

	private string connectionGroup;

	private bool haveContentLength;

	private long contentLength;

	private HttpContinueDelegate continueDelegate;

	private CookieContainer cookieContainer;

	private ICredentials credentials;

	private bool haveResponse;

	private bool requestSent;

	private WebHeaderCollection webHeaders;

	private bool keepAlive;

	private int maxAutoRedirect;

	private string mediaType;

	private string method;

	private string initialMethod;

	private bool pipelined;

	private bool preAuthenticate;

	private bool usedPreAuth;

	private Version version;

	private bool force_version;

	private Version actualVersion;

	private IWebProxy proxy;

	private bool sendChunked;

	private ServicePoint servicePoint;

	private int timeout;

	private WebRequestStream writeStream;

	private HttpWebResponse webResponse;

	private WebCompletionSource responseTask;

	private WebOperation currentOperation;

	private int aborted;

	private bool gotRequestStream;

	private int redirects;

	private bool expectContinue;

	private bool getResponseCalled;

	private object locker;

	private bool finished_reading;

	private DecompressionMethods auto_decomp;

	private static int defaultMaxResponseHeadersLength;

	private int readWriteTimeout;

	private MonoTlsProvider tlsProvider;

	private MonoTlsSettings tlsSettings;

	private ServerCertValidationCallback certValidationCallback;

	private AuthorizationState auth_state;

	private AuthorizationState proxy_auth_state;

	private string host;

	[NonSerialized]
	internal Func<Stream, Task> ResendContentFactory;

	private bool unsafe_auth_blah;

	public Uri Address
	{
		get
		{
			return null;
		}
		internal set
		{
		}
	}

	public virtual bool AllowAutoRedirect
	{
		set
		{
		}
	}

	public virtual bool AllowWriteStreamBuffering
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public DecompressionMethods AutomaticDecompression
	{
		get
		{
			return DecompressionMethods.None;
		}
		set
		{
		}
	}

	internal bool InternalAllowBuffering => false;

	private bool MethodWithBuffer => false;

	internal MonoTlsProvider TlsProvider => null;

	internal MonoTlsSettings TlsSettings => null;

	public X509CertificateCollection ClientCertificates => null;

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

	internal long InternalContentLength
	{
		set
		{
		}
	}

	internal bool ThrowOnError { get; set; }

	public virtual CookieContainer CookieContainer
	{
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

	public string Host
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool KeepAlive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int MaximumAutomaticRedirections
	{
		set
		{
		}
	}

	public int ReadWriteTimeout => 0;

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

	public Version ProtocolVersion
	{
		get
		{
			return null;
		}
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

	public override Uri RequestUri => null;

	public bool SendChunked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ServicePoint ServicePoint => null;

	internal ServicePoint ServicePointNoLock => null;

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

	public string TransferEncoding => null;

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

	public bool UnsafeAuthenticatedConnectionSharing => false;

	internal bool ExpectContinue
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal Uri AuthUri => null;

	internal bool ProxyQuery => false;

	internal ServerCertValidationCallback ServerCertValidationCallback => null;

	internal bool FinishedReading
	{
		set
		{
		}
	}

	internal bool Aborted => false;

	static HttpWebRequest()
	{
	}

	public HttpWebRequest(Uri uri)
	{
	}

	[Obsolete]
	protected HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void ResetAuthorization()
	{
	}

	private static bool CheckValidHost(string scheme, string val)
	{
		return false;
	}

	internal ServicePoint GetServicePoint()
	{
		return null;
	}

	private WebOperation SendRequest(bool redirecting, BufferOffsetSize writeBuffer, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<Stream> MyGetRequestStreamAsync(CancellationToken cancellationToken)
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

	internal static Task<T> RunWithTimeout<T>(Func<CancellationToken, Task<T>> func, int timeout, Action abort)
	{
		return null;
	}

	private Task<T> RunWithTimeout<T>(Func<CancellationToken, Task<T>> func)
	{
		return null;
	}

	private Task<HttpWebResponse> MyGetResponseAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<(HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation)> GetResponseFromData(WebResponseStream stream, CancellationToken cancellationToken)
	{
		return null;
	}

	internal static Exception FlattenException(Exception e)
	{
		return null;
	}

	private WebException GetWebException(Exception e)
	{
		return null;
	}

	internal static WebException CreateRequestAbortedException()
	{
		return null;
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

	public override void Abort()
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void CheckRequestStarted()
	{
	}

	internal void DoContinueDelegate(int statusCode, WebHeaderCollection headers)
	{
	}

	private void RewriteRedirectToGet()
	{
	}

	private bool Redirect(HttpStatusCode code, WebResponse response)
	{
		return false;
	}

	private string GetHeaders()
	{
		return null;
	}

	private void DoPreAuthenticate()
	{
	}

	internal byte[] GetRequestHeaders()
	{
		return null;
	}

	private (WebOperation, bool) HandleNtlmAuth(WebResponseStream stream, HttpWebResponse response, BufferOffsetSize writeBuffer, CancellationToken cancellationToken)
	{
		return default;
	}

	private bool CheckAuthorization(WebResponse response, HttpStatusCode code)
	{
		return false;
	}

	private (Task<BufferOffsetSize>, WebException) GetRewriteHandler(HttpWebResponse response, bool redirect)
	{
		return default;
	}

	private (bool, bool, Task<BufferOffsetSize>, WebException) CheckFinalStatus(HttpWebResponse response)
	{
		return default;
	}

	[Obsolete]
	public HttpWebRequest()
	{
	}
}
