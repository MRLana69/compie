using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct LayerMask
{
	private int m_Mask;

	public static implicit operator int(LayerMask mask)
	{
		return 0;
	}

	public static implicit operator LayerMask(int intVal)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	public static int NameToLayer(string layerName)
	{
		return 0;
	}
}
