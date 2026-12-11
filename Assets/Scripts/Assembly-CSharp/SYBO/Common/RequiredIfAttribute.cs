using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Common
{
	public class RequiredIfAttribute : JsonPropertyValidationAttribute
	{
		public string ConditionFieldPath { get; set; }

		public object ReferenceValue { get; set; }

		public RequiredIfAttribute(string conditionfieldPath)
		{
		}

		public RequiredIfAttribute(string conditionFieldPath, object value)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}

		private string GetConditionSerializedName(JsonFieldInfo fieldInfo)
		{
			return null;
		}

		private void SetConditionValue(JsonFieldInfo fieldInfo, JsonSchema isValue)
		{
		}
	}
}
