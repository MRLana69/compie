using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public sealed class DownloadHandlerBuffer : DownloadHandler
{
	private static IntPtr Create(DownloadHandlerBuffer obj)
	{
		return (IntPtr)0;
	}

	private void InternalCreateBuffer()
	{
	}

	protected override byte[] GetData()
	{
		return null;
	}

	private byte[] InternalGetData()
	{
		return null;
	}
}
