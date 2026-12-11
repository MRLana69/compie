using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal sealed class NativeWritableSelfAttribute : Attribute
{
	public bool WritableSelf { set; }
}
