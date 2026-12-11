using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class MaximumValueAttribute : JsonPropertyValidationAttribute
	{
		private readonly long? _maxIntegral;

		private readonly double? _maxFloating;

		public MaximumValueAttribute(long maximum)
		{
		}

		public MaximumValueAttribute(double maximum)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
