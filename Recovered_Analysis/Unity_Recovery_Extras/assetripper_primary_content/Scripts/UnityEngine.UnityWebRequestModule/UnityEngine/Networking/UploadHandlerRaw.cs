using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public sealed class UploadHandlerRaw : UploadHandler
{
	private static IntPtr Create(UploadHandlerRaw self, byte[] data)
	{
		return (IntPtr)0;
	}

	public UploadHandlerRaw(byte[] data)
	{
	}
}
