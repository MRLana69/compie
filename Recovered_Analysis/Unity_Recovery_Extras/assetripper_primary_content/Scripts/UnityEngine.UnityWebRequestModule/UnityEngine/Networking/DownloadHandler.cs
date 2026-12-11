using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public class DownloadHandler : IDisposable
{
	[NonSerialized]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal IntPtr m_Ptr;

	public string error => null;

	public byte[] data => null;

	public string text => null;

	[UnityEngine.Bindings.NativeMethod]
	private void Release()
	{
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal DownloadHandler()
	{
	}

	~DownloadHandler()
	{
	}

	public void Dispose()
	{
	}

	private string GetErrorMsg()
	{
		return null;
	}

	protected virtual byte[] GetData()
	{
		return null;
	}

	protected virtual string GetText()
	{
		return null;
	}

	private Encoding GetTextEncoder()
	{
		return null;
	}

	private string GetContentType()
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	protected virtual void ReceiveContentLengthHeader(ulong contentLength)
	{
	}

	[Obsolete]
	protected virtual void ReceiveContentLength(int contentLength)
	{
	}

	protected static T GetCheckedDownloader<T>(UnityWebRequest www) where T : DownloadHandler
	{
		return null;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.NativeThrows]
	internal static byte[] InternalGetByteArray(DownloadHandler dh)
	{
		return null;
	}
}
