using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
public class WeakReference : ISerializable
{
	private bool isLongReference;

	private GCHandle gcHandle;

	public virtual bool IsAlive => false;

	public virtual object Target
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool TrackResurrection => false;

	private void AllocateHandle(object target)
	{
	}

	protected WeakReference()
	{
	}

	public WeakReference(object target)
	{
	}

	public WeakReference(object target, bool trackResurrection)
	{
	}

	protected WeakReference(SerializationInfo info, StreamingContext context)
	{
	}

	~WeakReference()
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
