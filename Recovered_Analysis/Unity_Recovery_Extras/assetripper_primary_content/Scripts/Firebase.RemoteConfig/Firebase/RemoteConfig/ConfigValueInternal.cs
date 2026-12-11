using System;
using System.Runtime.InteropServices;

namespace Firebase.RemoteConfig;

internal class ConfigValueInternal : IDisposable
{
	private HandleRef swigCPtr;

	protected bool swigCMemOwn;

	public Firebase.CharVector data => null;

	public ValueSource source => ValueSource.StaticValue;

	internal ConfigValueInternal(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~ConfigValueInternal()
	{
	}

	public virtual void Dispose()
	{
	}
}
