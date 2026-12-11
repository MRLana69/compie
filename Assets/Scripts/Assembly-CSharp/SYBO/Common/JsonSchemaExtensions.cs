using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Common
{
	public static class JsonSchemaExtensions
	{
		public const string AllOfKey = "allOf";

		public const string OneOfKey = "oneOf";

		public const string AnyOfKey = "anyOf";

		public const string NotKey = "not";

		public const string ConstKey = "const";

		public const string IfKey = "if";

		public const string ThenKey = "then";

		public static JsonSchema SetConstValue(this JsonSchema jsonSchema, object value)
		{
			return null;
		}

		public static void If(this JsonSchema jsonSchema, string propertyName, JsonSchema propertySchema)
		{
		}

		public static JsonSchema Not(this JsonSchema jsonSchema, JsonSchema negatedSchema)
		{
			return null;
		}

		public static void Then(this JsonSchema jsonSchema, string propertyName, JsonSchema propertySchema)
		{
		}

		public static void Then(this JsonSchema jsonSchema, JsonSchema thenSchema)
		{
		}

		public static void AddAllOf(this JsonSchema jsonSchema, params JsonSchema[] conditions)
		{
		}

		public static void AddOneOf(this JsonSchema jsonSchema, params JsonSchema[] conditions)
		{
		}

		public static void AddAnyOf(this JsonSchema jsonSchema, params JsonSchema[] conditions)
		{
		}

		public static void AddSchemaCombination(this JsonSchema jsonSchema, JsonSchemaCombinationMethod method, params JsonSchema[] conditions)
		{
		}

		public static void AddSchemaCombination(this JsonSchema jsonSchema, JsonSchemaCombinationMethod method, JsonList conditionList)
		{
		}

		private static string GetCombinationMethodKey(JsonSchemaCombinationMethod method)
		{
			return null;
		}

		public static JsonSchema GetOrCreateSchema(this JsonSchema jsonSchema, string name)
		{
			return null;
		}

		public static JsonSchema GetPropertyNamesSchema(this JsonSchema schema)
		{
			return null;
		}
	}
}
