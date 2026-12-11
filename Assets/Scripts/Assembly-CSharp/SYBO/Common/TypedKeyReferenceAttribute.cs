using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Common
{
	public class TypedKeyReferenceAttribute : JsonPropertyValidationAttribute
	{
		private Type _referencedType;

		private bool _referenceByKey;

		public TypedKeyReferenceAttribute(Type type, bool referenceByKey = false)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
