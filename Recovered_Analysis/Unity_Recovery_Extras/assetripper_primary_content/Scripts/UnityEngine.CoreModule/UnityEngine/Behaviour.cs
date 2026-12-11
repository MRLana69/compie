using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class Behaviour : Component
{
	[UnityEngine.Bindings.NativeProperty]
	[UnityEngine.Scripting.RequiredByNativeCode]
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

	[UnityEngine.Bindings.NativeProperty]
	public bool isActiveAndEnabled
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}
}
