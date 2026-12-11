using System.Collections.Generic;

namespace SYBO.Components.Json
{
	public class JsonList : List<object>
	{
		public static JsonList EmptyList => null;

		public JsonList()
		{
		}

		public JsonList(int capacity)
		{
		}

		public JsonDict GetDict(int index)
		{
			return null;
		}

		public JsonList GetList(int index)
		{
			return null;
		}

		public int GetInt(int index, int defaultValue = 0)
		{
			return 0;
		}

		public long GetInt64(int index, long defaultValue = 0L)
		{
			return 0L;
		}

		public float GetFloat(int index, float defaultValue = 0f)
		{
			return 0f;
		}

		public double GetDouble(int index, double defaultValue = 0.0)
		{
			return 0.0;
		}

		public bool GetBool(int index, bool defaultValue = false)
		{
			return false;
		}

		public string GetString(int index, string defaultValue = "")
		{
			return null;
		}

		public static JsonList ParseString(string json)
		{
			return null;
		}
	}
}
