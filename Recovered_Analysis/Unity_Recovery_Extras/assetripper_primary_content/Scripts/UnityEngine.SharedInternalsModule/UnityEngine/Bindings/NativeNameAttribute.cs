using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class NativeNameAttribute : Attribute
{
	public string Name { set; }

	public NativeNameAttribute(string name)
	{
	}
}
