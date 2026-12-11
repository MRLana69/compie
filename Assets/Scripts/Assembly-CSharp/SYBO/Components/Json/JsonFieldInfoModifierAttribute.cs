using System;

namespace SYBO.Components.Json
{
	public abstract class JsonFieldInfoModifierAttribute : Attribute
	{
		public abstract void ModifyFieldInfo(JsonFieldInfo fieldInfo);
	}
}
