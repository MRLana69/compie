using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class NativeConditionalAttribute : Attribute
{
	public string Condition { set; }

	public bool Enabled { set; }

	public NativeConditionalAttribute(string condition)
	{
	}
}
