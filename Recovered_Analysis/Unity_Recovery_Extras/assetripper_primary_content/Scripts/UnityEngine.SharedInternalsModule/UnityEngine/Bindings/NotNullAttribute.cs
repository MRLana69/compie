using System;

namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class NotNullAttribute : Attribute
{
	public string Exception { set; }

	public NotNullAttribute(string exception = "ArgumentNullException")
	{
	}
}
