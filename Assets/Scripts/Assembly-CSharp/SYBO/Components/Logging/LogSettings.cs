using System;
using System.Collections.Generic;
using SYBO.Components.Settings;
using UnityEngine.Events;

namespace SYBO.Components.Logging
{
	[Serializable]
	public class LogSettings
	{
		public float MemoryBudget;

		public Dictionary<string, LogCategorySettings> Categories;

		[DebugSetting]
		public string LogsPathWin;

		[DebugSetting]
		public LogFTPSettings Ftp;

		[NonSerialized]
		public UnityEvent Changed;

		public bool ClearOnNewSceneLoaded;

		public int GetLogLevel(string categoryName)
		{
			return 0;
		}

		public bool HasLogLevel(string categoryName)
		{
			return false;
		}
	}
}
