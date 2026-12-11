using System.Collections.Generic;

namespace SYBO.Components.Json
{
	public class JsonDict : Dictionary<string, object>
	{
		public static JsonDict EmptyDict => null;

		public JsonDict()
		{
		}

		public JsonDict(int capacity)
		{
		}

		public JsonDict GetDict(string name)
		{
			return null;
		}

		public JsonDict GetOrCreateDict(string name)
		{
			return null;
		}

		public JsonList GetList(string name)
		{
			return null;
		}

		public JsonList GetOrCreateList(string name)
		{
			return null;
		}

		public int GetInt(string name, int defaultValue = 0)
		{
			return 0;
		}

		public long GetInt64(string name, long defaultValue = 0L)
		{
			return 0L;
		}

		public float GetFloat(string name, float defaultValue = 0f)
		{
			return 0f;
		}

		public double GetDouble(string name, double defaultValue = 0.0)
		{
			return 0.0;
		}

		public bool GetBool(string name, bool defaultValue = false)
		{
			return false;
		}

		public string GetString(string name, string defaultValue = "")
		{
			return null;
		}

		public string Serialize()
		{
			return null;
		}

		public static JsonDict Deserialize(string json)
		{
			return null;
		}
	}
}
