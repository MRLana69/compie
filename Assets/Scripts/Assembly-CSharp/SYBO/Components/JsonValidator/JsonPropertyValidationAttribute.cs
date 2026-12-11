using System;
using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public abstract class JsonPropertyValidationAttribute : Attribute
	{
		public abstract void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo);
	}
}
