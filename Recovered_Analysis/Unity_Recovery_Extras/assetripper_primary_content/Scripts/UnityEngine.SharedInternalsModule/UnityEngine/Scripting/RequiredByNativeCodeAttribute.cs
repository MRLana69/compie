using System;
using UnityEngine.Bindings;

namespace UnityEngine.Scripting;

[VisibleToOtherModules]
internal class RequiredByNativeCodeAttribute : Attribute
{
	public string Name { set; }

	public bool Optional { set; }

	public bool GenerateProxy { set; }

	public RequiredByNativeCodeAttribute()
	{
	}

	public RequiredByNativeCodeAttribute(string name)
	{
	}
}
