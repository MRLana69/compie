using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class NativeHeaderAttribute : Attribute
{
	public string Header { set; }

	public NativeHeaderAttribute(string header)
	{
	}
}
