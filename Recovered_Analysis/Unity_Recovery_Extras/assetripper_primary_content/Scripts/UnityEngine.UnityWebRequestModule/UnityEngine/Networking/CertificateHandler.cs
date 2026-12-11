using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public class CertificateHandler
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	[UnityEngine.Bindings.NativeMethod]
	private void Release()
	{
	}

	protected virtual bool ValidateCertificate(byte[] certificateData)
	{
		return false;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal bool ValidateCertificateNative(byte[] certificateData)
	{
		return false;
	}

	public void Dispose()
	{
	}
}
