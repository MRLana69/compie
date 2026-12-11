using System;
using System.Reflection;

namespace SYBO.Components.Json
{
	public class JsonFieldInfo
	{
		public FieldInfo Field;

		public Type ValueType;

		public bool IsKeyField;

		public bool SerializeByKey;

		public bool EnumAsString;

		public bool FailOnSizeLimit;

		public bool IgnoreIfDefault;

		public int SizeLimit;

		public string SerializedName;

		public string SerializedFileName;

		public object GetValue(object obj)
		{
			return null;
		}

		public void SetValue(object obj, object value)
		{
		}

		public object ReadValue(JsonDict json)
		{
			return null;
		}

		public object GetKey(object obj)
		{
			return null;
		}

		public void WriteValue(object value, JsonDict json)
		{
		}

		public string ToLimitedString(object value)
		{
			return null;
		}
	}
}
