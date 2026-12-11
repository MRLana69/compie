using System;
using System.Collections.Generic;
using SYBO.Components.Singletons;

namespace SYBO.Components.Logging
{
	[Serializable]
	public class LogManager : Singleton<LogManager>
	{
		private object _lockObject;

		private List<LogCategory> _categories;

		private LogCategorySettings[] _categorySettings;

		private LogSettings _settings;

		public LogSettings Settings
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IEnumerable<LogCategory> Categories => null;

		public string UserData { get; internal set; }

		public string CurrentScene { get; internal set; }

		private LogManager()
		{
		}

		public override void Initialize()
		{
		}

		private void OnLogSettingsChanged()
		{
		}

		private void ReflectionFindCategories()
		{
		}

		private void UpdateCategorySettings()
		{
		}

		public void NotifyEntry(LogEntry entry)
		{
		}

		public string GetCategoryText(int _filterCategory)
		{
			return null;
		}

		public int GetCategoriesCount()
		{
			return 0;
		}

		[Obsolete]
		public static void LogLongString(LogCategory category, int level, string data)
		{
		}
	}
}
