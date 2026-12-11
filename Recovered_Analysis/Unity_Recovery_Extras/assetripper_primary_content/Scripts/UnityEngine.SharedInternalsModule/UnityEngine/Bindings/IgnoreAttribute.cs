using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class IgnoreAttribute : Attribute
{
	public bool DoesNotContributeToSize { set; }
}
