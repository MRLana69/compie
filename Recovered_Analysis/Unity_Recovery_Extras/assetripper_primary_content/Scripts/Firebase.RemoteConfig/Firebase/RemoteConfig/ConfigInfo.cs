using System;
using System.Runtime.InteropServices;

namespace Firebase.RemoteConfig;

public sealed class ConfigInfo : IDisposable
{
	private HandleRef swigCPtr;

	private bool swigCMemOwn;

	private DateTime UnixEpochUtc;

	public LastFetchStatus LastFetchStatus => LastFetchStatus.Success;

	internal ConfigInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~ConfigInfo()
	{
	}

	public void Dispose()
	{
	}
}
