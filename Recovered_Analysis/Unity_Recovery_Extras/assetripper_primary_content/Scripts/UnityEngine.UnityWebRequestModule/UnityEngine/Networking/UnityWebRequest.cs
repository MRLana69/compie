using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public class UnityWebRequest : IDisposable
{
	internal enum UnityWebRequestMethod
	{
		Get = 0,
		Post = 1,
		Put = 2,
		Head = 3,
		Custom = 4
	}

	internal enum UnityWebRequestError
	{
		OK = 0,
		Unknown = 1,
		SDKError = 2,
		UnsupportedProtocol = 3,
		MalformattedUrl = 4,
		CannotResolveProxy = 5,
		CannotResolveHost = 6,
		CannotConnectToHost = 7,
		AccessDenied = 8,
		GenericHttpError = 9,
		WriteError = 10,
		ReadError = 11,
		OutOfMemory = 12,
		Timeout = 13,
		HTTPPostError = 14,
		SSLCannotConnect = 15,
		Aborted = 16,
		TooManyRedirects = 17,
		ReceivedNoData = 18,
		SSLNotSupported = 19,
		FailedToSendData = 20,
		FailedToReceiveData = 21,
		SSLCertificateError = 22,
		SSLCipherNotAvailable = 23,
		SSLCACertError = 24,
		UnrecognizedContentEncoding = 25,
		LoginFailed = 26,
		SSLShutdownFailed = 27,
		NoInternetConnection = 28
	}

	public enum Result
	{
		InProgress = 0,
		Success = 1,
		ConnectionError = 2,
		ProtocolError = 3,
		DataProcessingError = 4
	}

	[NonSerialized]
	internal IntPtr m_Ptr;

	[NonSerialized]
	internal DownloadHandler m_DownloadHandler;

	[NonSerialized]
	internal UploadHandler m_UploadHandler;

	[NonSerialized]
	internal CertificateHandler m_CertificateHandler;

	[NonSerialized]
	internal Uri m_Uri;

	public bool disposeCertificateHandlerOnDispose { get; set; }

	public bool disposeDownloadHandlerOnDispose { get; set; }

	public bool disposeUploadHandlerOnDispose { get; set; }

	public string method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string error => null;

	public string url
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public long responseCode => 0L;

	public bool isModifiable
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool isDone => false;

	public Result result
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return Result.InProgress;
		}
	}

	public ulong downloadedBytes => 0uL;

	public int redirectLimit
	{
		set
		{
		}
	}

	[Obsolete]
	public bool chunkedTransfer
	{
		set
		{
		}
	}

	public UploadHandler uploadHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DownloadHandler downloadHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CertificateHandler certificateHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int timeout
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeMethod]
	private static string GetWebErrorString(UnityWebRequestError err)
	{
		return null;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal static string GetHTTPStatusString(long responseCode)
	{
		return null;
	}

	internal static IntPtr Create()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.NativeMethod]
	private void Release()
	{
	}

	internal void InternalDestroy()
	{
	}

	private void InternalSetDefaults()
	{
	}

	public UnityWebRequest(string url)
	{
	}

	public UnityWebRequest(string url, string method)
	{
	}

	public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler)
	{
	}

	~UnityWebRequest()
	{
	}

	public void Dispose()
	{
	}

	private void DisposeHandlers()
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	internal UnityWebRequestAsyncOperation BeginWebRequest()
	{
		return null;
	}

	public UnityWebRequestAsyncOperation SendWebRequest()
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public void Abort()
	{
	}

	private UnityWebRequestError SetMethod(UnityWebRequestMethod methodType)
	{
		return UnityWebRequestError.OK;
	}

	internal void InternalSetMethod(UnityWebRequestMethod methodType)
	{
	}

	private UnityWebRequestError SetCustomMethod(string customMethodName)
	{
		return UnityWebRequestError.OK;
	}

	internal void InternalSetCustomMethod(string customMethodName)
	{
	}

	internal UnityWebRequestMethod GetMethod()
	{
		return UnityWebRequestMethod.Get;
	}

	internal string GetCustomMethod()
	{
		return null;
	}

	private UnityWebRequestError GetError()
	{
		return UnityWebRequestError.OK;
	}

	private string GetUrl()
	{
		return null;
	}

	private UnityWebRequestError SetUrl(string url)
	{
		return UnityWebRequestError.OK;
	}

	private void InternalSetUrl(string url)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private void SetRedirectLimitFromScripting(int limit)
	{
	}

	private UnityWebRequestError SetChunked(bool chunked)
	{
		return UnityWebRequestError.OK;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal UnityWebRequestError InternalSetRequestHeader(string name, string value)
	{
		return UnityWebRequestError.OK;
	}

	public void SetRequestHeader(string name, string value)
	{
	}

	private UnityWebRequestError SetUploadHandler(UploadHandler uh)
	{
		return UnityWebRequestError.OK;
	}

	private UnityWebRequestError SetDownloadHandler(DownloadHandler dh)
	{
		return UnityWebRequestError.OK;
	}

	private UnityWebRequestError SetCertificateHandler(CertificateHandler ch)
	{
		return UnityWebRequestError.OK;
	}

	private UnityWebRequestError SetTimeoutMsec(int timeout)
	{
		return UnityWebRequestError.OK;
	}

	public static UnityWebRequest Post(string uri, WWWForm formData)
	{
		return null;
	}

	private static void SetupPost(UnityWebRequest request, WWWForm formData)
	{
	}
}
