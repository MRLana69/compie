using System;
using System.Collections.Generic;
using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class JsonSchema : JsonDict
	{
		public enum Type
		{
			Null = 0,
			Boolean = 1,
			Object = 2,
			Array = 3,
			Number = 4,
			Integer = 5,
			String = 6
		}

		public enum StringFormatType
		{
			Default = 0,
			DateTime = 1,
			Time = 2,
			Date = 3,
			Email = 4,
			IdnEmail = 5,
			Hostname = 6,
			IdnHostname = 7,
			Ipv4 = 8,
			Ipv6 = 9,
			Uri = 10,
			UriReference = 11,
			Iri = 12,
			IriReference = 13,
			UriTemplate = 14,
			JsonPointer = 15,
			RelativeJsonPointer = 16,
			Regex = 17
		}

		public const string TypeKey = "type";

		public const string EnumKey = "enum";

		public const string ItemsKey = "items";

		public const string PropertiesKey = "properties";

		public const string AdditionalPropertiesKey = "additionalProperties";

		public const string PropertyNamesKey = "propertyNames";

		public const string RequiredKey = "required";

		public const string FormatKey = "format";

		public const string MinItemsKey = "minItems";

		public const string MaxItemsKey = "maxItems";

		public const string MinPropertiesKey = "minProperties";

		public const string MaxPropertiesKey = "maxProperties";

		public const string MinimumKey = "minimum";

		public const string MaximumKey = "maximum";

		public const string DefinitionsKey = "definitions";

		public const string RefKey = "$ref";

		public const string SyboClassReferenceKey = "$syboClassReference";

		public const string SyboReferenceableKey = "$syboReferenceable";

		public JsonSchema(Type schemaType)
		{
		}

		public JsonSchema()
		{
		}

		public bool AllowsType(Type schemaType)
		{
			return false;
		}

		public JsonSchema OverrideType(Type newType)
		{
			return null;
		}

		public JsonSchema AddType(Type schemaType)
		{
			return null;
		}

		public JsonSchema AddProperty(string name, JsonSchema schema)
		{
			return null;
		}

		public JsonSchema GetPropertyOrNull(string name)
		{
			return null;
		}

		public JsonSchema AddRequired(string propertyName)
		{
			return null;
		}

		public JsonSchema SetEnumValues(IEnumerable<object> enumValues)
		{
			return null;
		}

		public IList<object> GetEnumValuesOrNull()
		{
			return null;
		}

		public JsonSchema SetMinItems(int minItems)
		{
			return null;
		}

		public JsonSchema SetMaxItems(int maxItems)
		{
			return null;
		}

		public JsonSchema SetMinProperties(int minProperties)
		{
			return null;
		}

		public JsonSchema SetMaxProperties(int maxProperties)
		{
			return null;
		}

		public JsonSchema SetMinimum(long minimum)
		{
			return null;
		}

		public JsonSchema SetMinimum(double minimum)
		{
			return null;
		}

		public JsonSchema SetMaximum(long maximum)
		{
			return null;
		}

		public JsonSchema SetMaximum(double maximum)
		{
			return null;
		}

		public JsonSchema SetItemsSchema(JsonSchema itemsSchema)
		{
			return null;
		}

		public JsonSchema GetItemsSchemaOrNull()
		{
			return null;
		}

		public JsonSchema SetAdditionalPropertiesSchema(JsonSchema additionalPropertiesSchema)
		{
			return null;
		}

		public JsonSchema SetAdditionalPropertiesSchema(bool additionalPropertiesSchema)
		{
			return null;
		}

		public JsonSchema GetAdditionalPropertiesSchema()
		{
			return null;
		}

		public JsonSchema SetPropertyNamesSchema(JsonSchema propertyNamesSchema)
		{
			return null;
		}

		public bool HasDefinitionSchema(System.Type dataModel)
		{
			return false;
		}

		public JsonSchema AddDefinitionSchema(System.Type dataModel, JsonSchema objectSchema)
		{
			return null;
		}

		public JsonSchema SetSchemaRef(System.Type targetType)
		{
			return null;
		}

		public JsonSchema SetSyboClassReference(System.Type targetType)
		{
			return null;
		}

		public JsonSchema SetSyboReferenceable(System.Type type)
		{
			return null;
		}

		public JsonSchema SetJsonSchema7()
		{
			return null;
		}

		public JsonSchema SetStringFormat(StringFormatType formatType)
		{
			return null;
		}

		public JsonSchema SetPattern(string pattern)
		{
			return null;
		}

		private void AssertType(string reason, params Type[] types)
		{
		}

		public static JsonSchema Create(Type schemaType)
		{
			return null;
		}

		private static string GetTypeString(Type typeEnum)
		{
			return null;
		}

		private static string GetFormatString(StringFormatType formatType)
		{
			return null;
		}
	}
}
