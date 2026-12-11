using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public class UploadHandler : IDisposable
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	public string contentType
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeMethod]
	private void Release()
	{
	}

	internal UploadHandler()
	{
	}

	~UploadHandler()
	{
	}

	public void Dispose()
	{
	}

	internal virtual void SetContentType(string newContentType)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void InternalSetContentType(string newContentType)
	{
	}
}
