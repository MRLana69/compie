using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public class Collider : Component
{
	public bool enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Rigidbody attachedRigidbody
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return null;
		}
	}

	public bool isTrigger
	{
		set
		{
		}
	}

	public Bounds bounds => default;

	[SpecialName]
	private void get_bounds_Injected(out Bounds ret)
	{
		ret = default;
	}
}
