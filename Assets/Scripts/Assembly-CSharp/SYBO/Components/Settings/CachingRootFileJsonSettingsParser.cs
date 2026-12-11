using System;
using System.Collections.Generic;

namespace SYBO.Components.Settings
{
	public class CachingRootFileJsonSettingsParser : ISettingsParser
	{
		public delegate string FileTextByPathGetter(string path);

		private FileTextByPathGetter _getFileText;

		private Dictionary<Type, object> _cachedSettings;

		public CachingRootFileJsonSettingsParser(FileTextByPathGetter getFileText, Type rootSettingsType, string rootSettingsPath)
		{
		}

		object ISettingsParser.ReflectionReadSettings(Type settingsType)
		{
			return null;
		}

		private string GetFileText(string path)
		{
			return null;
		}

		private void LoadRootSettings(Type rootSettingsType, string rootSettingsPath)
		{
		}
	}
}
