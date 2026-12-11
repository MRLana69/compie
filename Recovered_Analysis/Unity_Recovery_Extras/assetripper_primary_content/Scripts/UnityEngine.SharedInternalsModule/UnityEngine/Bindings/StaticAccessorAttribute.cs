using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class StaticAccessorAttribute : Attribute
{
	public string Name { set; }

	public StaticAccessorType Type { set; }

	[VisibleToOtherModules]
	internal StaticAccessorAttribute(string name)
	{
	}

	public StaticAccessorAttribute(string name, StaticAccessorType type)
	{
	}
}
