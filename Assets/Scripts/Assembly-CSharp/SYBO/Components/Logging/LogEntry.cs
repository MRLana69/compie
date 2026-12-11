using UnityEngine;

namespace SYBO.Components.Logging
{
	public class LogEntry
	{
		public int Count;

		public LogType EntryType;

		public string Condition;

		public string Stacktrace;

		public int SampleId;

		public int CategoryId;

		public bool WasDuplicate;

		public float time;

		public byte loadedScene;

		public float memory;

		public float fps;

		public string fpsText;

		public LogEntry CreateCopy()
		{
			return null;
		}

		public float GetMemoryUsage()
		{
			return 0f;
		}
	}
}
