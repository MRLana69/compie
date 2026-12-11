using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kiloo.Common.LocalizationManager
{
	public class LocaleData : ScriptableObject
	{
		[Serializable]
		private struct SerializableLocale
		{
			public string nativeName;

			public bool isEnabled;

			public string language;

			public string region;

			public string[] extraRegions;
		}

		private const string RESOURCE_PATH = "Kiloo/LocalizationManager/LocaleData";

		private static LocaleData _instance;

		public Locale[] supportedLocales;

		public Dictionary<string, string> nativeNames;

		[SerializeField]
		private List<SerializableLocale> _locales;

		public static LocaleData instance => null;

		public Locale defaultLocale => null;

		private void Load()
		{
		}
	}
}
