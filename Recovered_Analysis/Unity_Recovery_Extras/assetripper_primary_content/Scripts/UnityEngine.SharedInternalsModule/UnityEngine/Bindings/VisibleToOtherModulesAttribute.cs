using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class VisibleToOtherModulesAttribute : Attribute
{
	public VisibleToOtherModulesAttribute()
	{
	}

	public VisibleToOtherModulesAttribute(params string[] modules)
	{
	}
}
