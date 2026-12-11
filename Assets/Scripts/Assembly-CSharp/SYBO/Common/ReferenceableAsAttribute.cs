using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Common
{
	public class ReferenceableAsAttribute : JsonPropertyValidationAttribute
	{
		private Type _referencedType;

		public ReferenceableAsAttribute(Type referencedType)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
