using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class NativeThrowsAttribute : Attribute
{
	public bool ThrowsException { set; }
}
