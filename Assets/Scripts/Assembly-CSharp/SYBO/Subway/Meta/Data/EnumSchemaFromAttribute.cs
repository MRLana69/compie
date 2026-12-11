using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class EnumSchemaFromAttribute : JsonPropertyValidationAttribute
	{
		public Type EnumSchemaProvider { get; }

		public EnumSchemaFromAttribute(Type enumSchemaProvider)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
