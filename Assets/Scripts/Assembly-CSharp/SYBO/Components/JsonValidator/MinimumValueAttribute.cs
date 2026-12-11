using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class MinimumValueAttribute : JsonPropertyValidationAttribute
	{
		private readonly long? _minIntegral;

		private readonly double? _minFloating;

		public MinimumValueAttribute(long minimum)
		{
		}

		public MinimumValueAttribute(double minimum)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
